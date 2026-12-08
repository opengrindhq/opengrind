A rehearsal studio asks musicians to confirm the slots it offers them. Each row of `musicians` is one musician, with a `stage_name`. Two musicians can have the same name, but each row is still its own musician.

Each row of `hold_requests` is one request sent to a musician, and `musician_id` says who it was sent to. `outcome` is 'confirmed' when the musician said yes, 'declined' when they said no, and 'timed_out' when no answer came in time. Every request points at a musician row, and `outcome` is never NULL.

For each musician, the confirmed share is the number of their requests with outcome 'confirmed', divided by the number of all their requests. Declined and timed-out requests count in the total. Round the share to two decimal places in the usual way (half up). A musician who was sent no requests at all still gets a row, and that row shows a share of 0.

## Output

Three columns: `musician_id`, `stage_name`, `confirmed_share`. One row for each musician in `musicians`, in ascending order of `musician_id`. Each musician appears once.
