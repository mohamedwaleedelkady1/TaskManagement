using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers
{
    /// <summary>
    /// Task Management API - CRUD operations for tasks
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        /// <summary>
        /// Get all tasks
        /// </summary>
        /// <returns>List of all tasks</returns>
        /// <response code="200">Returns the list of tasks</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetAll()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        /// <summary>
        /// Get a task by ID
        /// </summary>
        /// <param name="id">Task ID</param>
        /// <returns>The task with the specified ID</returns>
        /// <response code="200">Returns the task</response>
        /// <response code="404">Task not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TaskItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskItem>> GetById(int id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);
            if (task == null)
            {
                return NotFound(new { message = "Task not found." });
            }
            return Ok(task);
        }

        /// <summary>
        /// Get tasks filtered by completion status
        /// </summary>
        /// <param name="isCompleted">Filter by completion status (true/false)</param>
        /// <returns>List of filtered tasks</returns>
        /// <response code="200">Returns the filtered list of tasks</response>
        [HttpGet("filter/by-completion")]
        [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetByCompletionStatus([FromQuery] bool isCompleted)
        {
            var tasks = await _taskService.GetTasksByCompletionStatusAsync(isCompleted);
            return Ok(tasks);
        }

        /// <summary>
        /// Get tasks sorted by due date
        /// </summary>
        /// <param name="ascending">Sort in ascending order (default: true)</param>
        /// <returns>List of sorted tasks</returns>
        /// <response code="200">Returns the sorted list of tasks</response>
        [HttpGet("sort/by-due-date")]
        [ProducesResponseType(typeof(IEnumerable<TaskItem>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetSortedByDueDate([FromQuery] bool ascending = true)
        {
            var tasks = await _taskService.GetTasksSortedByDueDateAsync(ascending);
            return Ok(tasks);
        }

        /// <summary>
        /// Create a new task
        /// </summary>
        /// <param name="task">Task object to create</param>
        /// <returns>The created task</returns>
        /// <response code="201">Returns the newly created task</response>
        /// <response code="400">Invalid input or validation error</response>
        [HttpPost]
        [ProducesResponseType(typeof(TaskItem), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TaskItem>> Create([FromBody] TaskItem task)
        {
            var (createdTask, error) = await _taskService.CreateTaskAsync(task);
            
            if (!string.IsNullOrEmpty(error))
            {
                return BadRequest(new { message = error });
            }

            return CreatedAtAction(nameof(GetById), new { id = createdTask!.Id }, createdTask);
        }

        /// <summary>
        /// Update an existing task
        /// </summary>
        /// <param name="id">Task ID</param>
        /// <param name="task">Updated task object</param>
        /// <returns>The updated task</returns>
        /// <response code="200">Returns the updated task</response>
        /// <response code="400">Invalid input or validation error</response>
        /// <response code="404">Task not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(TaskItem), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TaskItem>> Update(int id, [FromBody] TaskItem task)
        {
            var (updatedTask, error) = await _taskService.UpdateTaskAsync(id, task);
            
            if (!string.IsNullOrEmpty(error))
            {
                if (error == "Task not found.")
                {
                    return NotFound(new { message = error });
                }
                return BadRequest(new { message = error });
            }

            return Ok(updatedTask);
        }

        /// <summary>
        /// Delete a task
        /// </summary>
        /// <param name="id">Task ID</param>
        /// <returns>No content if successful</returns>
        /// <response code="204">Task deleted successfully</response>
        /// <response code="404">Task not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, error) = await _taskService.DeleteTaskAsync(id);
            
            if (!success)
            {
                return NotFound(new { message = error });
            }

            return NoContent();
        }
    }
}
