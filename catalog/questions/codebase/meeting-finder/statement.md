You've just joined the team that runs the company's meeting finder. It keeps everyone's working hours and busy times, and answers two questions: when is the earliest a group can meet, and when is the whole group free.

People have reported wrong answers. Product also wants a new kind of question, and every calendar in the company is about to move in.

The tests call the `Scheduler` class in `{{path:scheduler}}`:

- `Scheduler()` starts with nobody.
- `{{sig:set_hours}}` sets when a person works, as `"HH:MM"` times. The hours are the same every day, weekends included. If `end` is earlier than `start`, the hours run past midnight: `"22:00"` to `"06:00"` starts each evening and ends the next morning. `start` and `end` are never the same. Anyone whose hours were never set works `"09:00"` to `"17:00"`.
- `{{sig:add_busy}}` marks a person busy, with times such as `"2026-03-02 09:30"`.
- `{{sig:add_calendar}}` marks a person busy for every line of a calendar export, and returns how many busy times it read, counting any that are ignored. A line is a start, the word `to` and an end, then an optional title: `2026-03-02 10:00 to 2026-03-02 11:00 Design review`. An end written without a date is on the start's date: `2026-03-02 14:00 to 15:30`. Blank lines, and lines whose first character other than a space is `#`, are skipped.
- `{{sig:earliest}}` returns when the earliest meeting of `minutes` minutes that everyone in `people` can make starts, such as `"2026-03-02 10:00"`, or `""` if none fits. The meeting starts at or after `after` and ends at or before `before`.
- `{{sig:free_slots}}` returns every stretch between `after` and `before` when everyone in `people` can meet, in time order, each as `"2026-03-02 09:00 to 2026-03-02 10:30"`. A stretch is as long as it can be, so no two touch, and stretches are cut at `after` and `before`.

The rules:

- Someone can meet at a minute that is inside their working hours and outside all their busy times.
- A stretch of time includes its start and runs up to its end without including it. Someone busy from 10:00 to 11:00 can meet at 11:00, so a one-hour meeting fits from 10:00 to 11:00 between a busy time that ends at 10:00 and one that starts at 11:00. Working hours, busy times, meetings and slots all work this way.
- Busy times may overlap each other, cross midnight or last several days. A busy time that doesn't end after it starts is ignored.
- Names are compared exactly, so `"Ana"` and `"ana"` are two people. A name listed twice in `people` counts once. Someone the scheduler has never heard of works the default hours and is never busy.
- All times are in one time zone with no clock changes, so every day has 1,440 minutes. Midnight shows as `00:00` of the day it starts.
- Every time the tests send is valid and falls between the years 2000 and 2099. `minutes` is at least 1, `after` is earlier than `before`, and `people` names at least one person.

Run the tests to see where things stand.
