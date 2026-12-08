You've joined the team that runs the booking service of a small outpatient clinic. Each doctor keeps a weekly timetable in it, and patients book from the free slots the service works out from that timetable. The README at the project's root describes the service, its rules and every endpoint, and lists the demo data every start begins with.

Three reports reached the team this week:

- Dr Okafor tried to save a timetable with her Monday afternoon block listed before her Monday morning block. The service said two of her blocks overlap, though they don't.
- Patients say Dr Okafor's 11:30 slot, the last one of her morning, never shows up.
- Dr Vale's Thursday patients can't find him at all, although the README lists him Monday to Thursday.

Your ticket is to make doctor hours behave the way the README says. The doctor hours tests show each report as a failing test; the clock in the tests is fixed at Monday 15 March 2027, 09:00 clinic time. When you submit, more tests check the same rules on other cases.

The repository has other issues that this ticket doesn't cover, some of them listed in the README. Leave them alone: change only what the ticket needs, and keep every test that passes today passing.
