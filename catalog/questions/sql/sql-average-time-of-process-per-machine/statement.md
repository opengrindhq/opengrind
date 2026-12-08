A workshop logs the work of its machines. Each row of `press_log` is one entry in that log. `machine_id` is the machine that ran the process. `process_ref` names one process, and every process has exactly two entries on its machine: one with `phase` 'start' and one with `phase` 'end'. The two entries of a process always carry the same `process_ref`. `stamp` is the moment of the entry, as text in the form 'YYYY-MM-DD HH:MM:SS'. It can also carry fractions of a second, such as '2026-03-03 12:00:00.250'. No column is ever NULL. The entries can come in any order, and a machine can run several processes, in sequence or at the same time.

For each process, find its length in minutes, from its start stamp to its end stamp, with fractions of a second counted. Then, for each machine, average the lengths of its processes. Each process counts once, whatever the number of entries. Round the unrounded average to three decimals. Report every machine that has at least one process. A machine with one process reports the length of that process.

## Output

Two columns: `machine_id` and `avg_minutes`. One row for each machine, in ascending order of `machine_id`. `avg_minutes` is the average length in minutes, rounded to three decimals.
