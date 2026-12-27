Build a class `TaskManager` that keeps a list of tasks and runs the most urgent one when asked. Each task has an id, a priority and a user it belongs to. One user may own many tasks.

- `TaskManager(tasks)` starts with the given tasks. Each entry of `tasks` is `[user_id, task_id, priority]`, and all their task ids are different.
- `add(user_id, task_id, priority)` adds a task. No task in the list has this id now. An id may be used again once its earlier task has run or been removed.
- `edit(task_id, new_priority)` changes the priority of a task in the list. The new priority may be higher, lower or the same.
- `rmv(task_id)` removes a task in the list without running it.
- `exec_top()` runs the task with the highest priority, whoever owns it. If several tasks share that priority, it runs the one with the highest task id. The task leaves the list, and the call returns its user id. If the list is empty, it returns `-1`.

The picture shows the fourth example: the starting tasks, and the calls made after that.

<figure data-figure="question"></figure>

## Constraints

- `1 <= tasks.length <= 10^5`
- `0 <= user_id <= 10^5`
- `0 <= task_id <= 10^5`
- `0 <= priority <= 10^9` and `0 <= new_priority <= 10^9`
- Every `edit` and `rmv` names a task that is in the list.
- At most `2 * 10^5` calls in total to `add`, `edit`, `rmv` and `exec_top`.
