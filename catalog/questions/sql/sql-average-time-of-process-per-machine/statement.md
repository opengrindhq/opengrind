A workshop logs the work of its machines in `press_log`. Each row is one entry. `machine_id` is the machine, `process_ref` names the process, and `phase` is 'start' or 'end'.

Every process runs on one machine and has exactly two entries there, one start and one end, with the same `process_ref`. No two processes share a `process_ref`. `stamp` is the time of the entry, as text in the form 'YYYY-MM-DD HH:MM:SS'. It can also carry fractions of a second, such as '2026-03-03 12:00:00.250'. No column is ever NULL.

The rows can be in any order. A machine can run several processes, one after another or at the same time.

The length of a process is the time from its start to its end, in minutes, with fractions of a second counted. For each machine in the log, find the average length of its processes. Round only the average, to three decimals.

## Output

Two columns: `machine_id` and `avg_minutes`. One row for each machine, in ascending order of `machine_id`.
