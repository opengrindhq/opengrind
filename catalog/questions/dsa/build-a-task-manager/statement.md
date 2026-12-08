Build a class `TaskManager` that keeps track of tasks. Each task has an id, a priority, and the user it belongs to. One user may own many tasks.

- The constructor receives `tasks`, a list of `[user_id, task_id, priority]` entries, and adds each one.
- `add(user_id, task_id, priority)` adds a new task. The task id is not in use.
- `edit(task_id, new_priority)` changes the priority of a task that exists.
- `rmv(task_id)` removes a task that exists.
- `exec_top()` finds the most urgent task across all users: the highest priority, and among equal priorities the highest task id. It removes that task and returns its user id. If no task is left, it returns -1.

Task ids are unique at any moment. Every call is valid, so `edit` and `rmv` always name a task that exists.

## Constraints

- `1 <= tasks.length <= 10^5`
- `0 <= user_id <= 10^5`
- `0 <= task_id <= 10^5`
- `0 <= priority <= 10^9`
- `0 <= new_priority <= 10^9`
- At most `2 * 10^5` calls in total to `add`, `edit`, `rmv` and `exec_top`.
