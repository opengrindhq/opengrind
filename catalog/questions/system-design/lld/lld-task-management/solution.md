## The question {#question}

A small team keeps its work in a task manager. The work is split into projects, and each project holds tasks. A task has a title, an owner (the person it belongs to), a due day and a status.

A status is a word that says where the work stands: todo (not started), in-progress (being worked on), review (being checked) and done (accepted). Moving a task changes its status. The team allows only some moves, and every move is written down with the name of the person who made it.

{{figure: board}}

We follow one small team, Ann and Bo, through two projects, web and docs, and five tasks. Days are whole numbers, such as day 3.

1. Ann and Bo add design, build, guide, test and launch. Bo's first three tries at test are turned down.
2. Ann takes design through to done, and Bo starts build and puts it back.
3. On days 6 and 7 the team asks what is late, what is in todo, and who owns what.
4. Bo asks for a status nobody planned, and Ann reopens design.

Keep one problem in mind. Bo's test is waiting on another team, and he wants it in a status called blocked.

Your code must pass 38 tests in four stages, or groups: tasks (8 tests), moves (11), reports (10) and flows (9). Each test makes one TaskManager, the class the tests call, and calls it one call at a time.

A slip is a wrong version of one rule, written into a copy of our solution. Each step's slips are run on the tests of the stages so far: "3 of the 8 tasks tests" means three of them fail with the slip in. 0 means no test sees it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What does a task have, and where does it start? | A title, an owner and a due day, a whole number of 0 or more. It belongs to one project and starts in todo. Titles and project names may repeat. |
| How are projects and tasks named? | Projects are P- and a number, in the order opened. Tasks are T- and a number, counted across every project. |
| Which status changes are allowed? | todo to in-progress, in-progress back to todo or on to review, review back to in-progress or on to done. Nothing leaves done, and staying where you are is not a move. |
| Who may move a task, and what is kept? | Anyone with a name. A move that succeeds is written down as a line such as todo>in-progress by ann: the old status, the new one and who made it. |
| What reports does the team need? | A project's late tasks on a given day: not done, and due before that day, earliest due first, ties (equal due days) in the order added. How many of a project's tasks are in a status. Every task a person owns, in the order added. |
| Will the statuses change? | Yes. Later in the round the team adds its own statuses and moves, while the program runs. |
| What happens on a request that can't be met? | Nothing throws (raises an error). It changes nothing, and returns the empty string, false, 0 or an empty list, whichever fits. |
| Two calls at once, a clock, saving? | One call at a time. A day is a number passed in, and there is no clock. Nothing is saved. |

A call is written name(arguments), with the arguments in the order of the Takes column. '' is the empty string and [] an empty list. Names are lower case in calls, so ann is Ann, and by is the person making the move.

These are the calls, with the step that brings each later one.

| Call | Takes | Answers; when refused |
|---|---|---|
| add_project | name | the new id, such as P-4; '' |
| add_task | project, title, owner, due | the new id, such as T-8; '' |
| status | task | its status; '' |
| owner_of | task | its owner; '' |
| tasks_of | project | its task ids, in the order added; [] |
| move (step 3) | task, status, by | true; false |
| log (step 4) | task | its lines, oldest first; [] |
| overdue (step 5) | project, today | its late task ids; [] |
| count_by_status (step 6) | project, status | how many of its tasks are in it; 0 |
| tasks_of_owner (step 6) | owner | their task ids, in the order added; [] |
| add_transition (step 7) | from_status, to_status | true; false |

These are Python's names. Java spells them addProject, ownerOf and so on, as the class diagram does. The code below is in whichever language you read.

The code on this page is the reference: the tested code, in Java and Python. Every answer here holds for one call at a time.

We leave out accounts and logins: a person is a name on each call. Changing an owner, deleting, comments, priorities and real dates are out too.

## Step 1: Start with projects and tasks {#projects-tasks}

Ann opens a project called web and adds design for herself, due on day 3. Bo adds build, due day 6. Nothing yet holds either task.

> Think first: The prompt names a team, people, projects, tasks, statuses, moves and a log. Which of them need a class, and why?

Give a class only to a noun that holds something or does something the program must remember. The table goes through them.

{{figure: nouns}}

A person holds one thing, a name, so a person is a name that comes with each call: add_task(P-1, design, ann, 3) says Ann owns design. A team is only the people who call. A status, for now, is a word on the task. Moves and the log wait for steps 3 and 4.

A field is a value that each object of a class keeps. A Project's fields are its id, its name and its tasks in a list: a row of items kept in the order they were added. Here is Project whole.

{{code: Project}}

A Task holds its id, title, owner, due day and status. The status starts as todo. This is a sketch of the first Task; step 4 adds one field. In Java, final marks a field set only once, and long is a whole number that can pass two billion.

```java
class Task {
    final String id;
    final String title;
    final String owner;
    final long due;
    String status;

    Task(String id, String title, String owner, long due, String status) {
        this.id = id;
        this.title = title;
        this.owner = owner;
        this.due = due;
        this.status = status;
    }
}
```

```python
@dataclass
class Task:
    id: str
    title: str
    owner: str
    due: int
    status: str
```

In Python, a dataclass writes the constructor (the method that makes a new object) from the fields listed. A Task doesn't hold its project: nothing asked needs it, and the project lists the task.

The prompt also asks about interfaces. An interface is a Java type that lists the methods a class must have. No two classes here share methods, so none is needed yet.

Something must keep the projects and make the checks. A Tracker keeps the projects in a map: a lookup from a key to a value, here from a project's id to the project. It decides what each request may do.

TaskManager is the class the tests call. It holds one Tracker and passes each call to it, like this:

{{code: TaskManager.addProject}}

That makes TaskManager a **facade**: one thin class in front that passes each call on and decides no rule itself. The tests fix its methods, so the rules can change behind it without touching them.

| Option | Verdict |
|---|---|
| A class each for Team, Person, Status and Log as well | Works at a cost: a Person holds one name, and does nothing the word ann can't |
| The maps and the rules in TaskManager itself | Works at a cost: every new rule is then an edit to the class whose methods the tests fix |
| Project and Task hold data, Tracker keeps them, TaskManager passes calls on | Our pick |

The class diagram below draws each class as a box with a short note, and an arrow from the class that keeps another. It grows a little with every step.

{{figure: map@projects-tasks}}

The cost is two classes that only hold data, and a front class that only passes calls on. Next, Ann's first project has an empty name, and Bo's first three tries at test are refused. Nothing yet says what ids come after them.

## Step 2: Give out ids after the checks {#ids}

Bo's first three tries at test are refused. Nothing yet says whether a refused try uses up an id.

> Think first: Tasks T-1 to T-3 exist. Bo tries to add test with an empty title, then to P-9, which doesn't exist, then due day -1. All three are refused. What id should his fourth, valid try get?

If each try takes a number before it is checked, his real test becomes T-7, and owner_of(T-4) finds nothing. So check first, then number. add_project refuses an empty name first. Only then does it take the next id: one more than the number of projects held.

{{code: Tracker.addProject}}

add_task does the same. It finds the project and checks the title, the owner and the due day, and only then takes the next id: one more than the number of tasks held. Step 3 shows it.

A refused try returns before it reaches either map, so it uses no id. Task ids count across every project. So the tracker keeps a second map, from a task's id to the task, and finds T-3 without knowing its project.

{{code: Tracker.status}}

owner_of has the same shape: one lookup, and '' for nothing found. tasks_of lists a project's task ids, or [] for a missing project.

The figure runs every add in the order it was made.

{{figure: tries}}

- Ann's project with no name gets ''. Then web is P-1, design T-1, build T-2, docs P-2 and guide T-3.
- Bo's three refused tries each get '', so his fourth is T-4, and Ann's launch is T-5.
- status(T-3) is todo, owner_of(T-4) is bo, and status(T-9) is ''.
- tasks_of(P-1) is [T-1, T-2, T-4, T-5]: design, build, test and launch. tasks_of(P-2) is [T-3].

| Slip | What happens | Tests that fail |
|---|---|---|
| A number taken at the top of add_task, before its checks | Bo's test is T-7 and launch T-8, so owner_of(T-4) is '' | 3 of the 8 tasks tests |
| Each project numbers its own tasks, from its list | guide in docs is T-1, design's id, and replaces design in the map of tasks | 1 of the 8 |

A counter, a number that goes up by one, in place of the map's size changes no answer, 0 of the 8, since nothing is ever removed. It costs one more field, and stays right the day a task can be deleted.

{{figure: map@ids}}

Two maps hold the same tasks, and add_task writes every task into both. Next, Ann moves design from todo straight to done. Nothing stops her.

## Step 3: Keep the allowed moves in a table {#allowed-moves}

Ann moves design from todo straight to done. If move only sets the status, it says true, and design skips in-progress and review. Bo moves test to blocked, a status nobody has, and that says true too.

> Think first: Design, T-1, is in todo. Ann moves it to done, then in-progress, then review. Bo moves it to review again, then done. Which of these five tries should say true?

Here are the four statuses and the five moves the team allows between them.

{{figure: life}}

The allowed moves are pairs of statuses, so we store them as data. Workflow, a new class, holds a map from each status to the set of statuses that may follow it. A set is a collection that holds each value once and answers whether it holds a given one. A status with its set is a row.

can_move answers with one lookup: is the new status in the old one's set?

{{code: Workflow.canMove}}

Workflow's constructor fills four rows, with five moves between them; step 7 shows it. done's set is empty, so nothing leaves done, and no line of code says so. No status is in its own set, so staying put is refused. blocked is in no set, so the same lookup refuses it.

Workflow also keeps the first status, START, the word todo, and add_task writes it into every new task. Here is add_task whole.

{{code: Tracker.addTask}}

move finds the task, checks the name is not empty, and asks can_move. Only on a yes does it set the status; step 4 shows move whole.

The figure lays the map out as a table, then looks up three of design's moves in it.

{{figure: table}}

- Ann's move of design to done is false: done is not in todo's set.
- Her moves to in-progress and review are true, and Bo's second move to review is false.
- A move of design to done with an empty name is false. Bo's move to done is true.
- After that, Ann's move back to review is false, and status(T-1) is done.

Bo also takes build to in-progress and back to todo: true, true. A move of T-9, which doesn't exist, is false, and so is Bo's move of test to blocked.

Statuses with the moves allowed between them make a **state machine**: a set of statuses, and the moves allowed from each one to another. Workflow keeps ours as a map.

| Option | Verdict |
|---|---|
| A chain of ifs on the old and the new status, inside move | Works at a cost: all 19 tasks and moves tests pass, but each move the team adds is an edit to move |
| A class for each status, listing what may follow it | Works at a cost: four classes that differ by one list, and a status made up later has no class |
| A map from a status to the statuses that may follow it | Our pick |

| Slip | What happens | Tests that fail |
|---|---|---|
| Set any new status, refusing only the one the task has | design goes from todo to done, then back to in-progress, and test goes to blocked | 5 of the 19 tasks and moves tests |
| Let a task move to the status it is in | Bo's second move of design to review says true | 2 of the 19 |
| Skip the check on the name | the nameless move of design to done says true | 1 of the 19 |

{{figure: map@allowed-moves}}

The cost is one more class, and reading move no longer shows the moves; you read the table. Next, Bo asks who moved design to done, and from where. The status says only done.

## Step 4: Record each move after the check {#move-log}

Bo asks who moved design to done, and what it was before. The task holds one word, done, and nothing remembers the moves that got it there.

> Think first: Design made three moves that said true: Ann's to in-progress and review, then Bo's to done. Four more said false. What should log(T-1), design's log, answer?

Each successful move leaves a record, a Change. It holds the old status, the new one and who made it, and its line() writes them as one line.

{{code: Change}}

Java can't name a field new, since new is a word of the language, so both name it next. In Python, frozen means no field can be set once the Change is made. That makes a Change a **value object**: a small record that is never changed once made, and stands for its values.

Each task keeps its records in a list, oldest first. Here is Task whole, with that list.

{{code: Task}}

Order matters in move. Find the task, check the name, ask the table. Only on a yes, write the record, then set the status, so the record still sees the old one. Here is move whole.

{{code: Tracker.move}}

The figure follows two of Ann's and Bo's tries at done through those parts.

{{figure: two-tries}}

Ann's try from todo stops at the table, before either write, and leaves nothing behind. Bo's try from review passes all three checks, writes review>done by bo, and only then sets done.

log asks each record for its line, oldest first, and answers [] for a task that doesn't exist.

{{code: Tracker.log}}

So log(T-1) is [todo>in-progress by ann, in-progress>review by ann, review>done by bo]. Design's four refused moves left no line. Build's is [todo>in-progress by bo, in-progress>todo by bo]. Guide's is []: adding a task writes no line.

| Slip | What happens | Tests that fail |
|---|---|---|
| Write the line first, then check | design's log holds seven lines, among them todo>done by ann and review>done by no name, for moves that said false | 5 of the 19 tasks and moves tests |
| Set the new status, then write the record | the record reads the status already changed, so design's first line is in-progress>in-progress by ann | 7 of the 19 |

Writing the line first and taking it back on a refusal passes all 19, at the cost of a write and an undo on every refused move.

Two other choices fail none of the 19. A log of finished strings fixes each line's form when it is written. Reading the status from the last record makes every status read look in a list.

{{figure: map@move-log}}

The cost is one record for every move, kept for good, and the status held twice: as a field and in the last record. Next, it is day 7, and the team asks which of web's tasks are late.

## Step 5: List late tasks by due day {#late}

On day 6 the team asks which of web's tasks are late, and on day 7 again. On day 7, build and launch are both late, and due the same day.

> Think first: Web's tasks, in the order added, are design (done, due day 3), build (todo, due 6), test (todo, due 2) and launch (todo, due 6). Which are late on day 6, and in what order? And on day 7?

Late is a filter, a test each task passes or fails: not in done, and due before the day asked. overdue keeps the tasks that pass in a new list, then sorts that list by due day.

{{code: Tracker.overdue}}

A sort orders a list by a key, the value it compares, here the due day. Both languages' sorts are a **stable sort**: a sort that leaves items that compare equal in the order they came in. Java's List.sort and Python's list.sort both are, so build stays before launch with no rule written for ties.

The figure puts web's four tasks against the two days.

{{figure: days}}

On day 6, overdue(P-1, 6) is [T-4]: only test is late. Build and launch are due that day, and design is done. On day 7, overdue(P-1, 7) is [T-4, T-2, T-5]: test, then build and launch in the order added.

In docs on day 7, overdue(P-2, 7) is [T-3], Ann's guide. A project that doesn't exist has none. The project's own list is never sorted, so tasks_of(P-1) is still [T-1, T-2, T-4, T-5].

| Slip | What happens | Tests that fail |
|---|---|---|
| A task due on the day itself is late too | on day 6 web lists test, build and launch | 1 of the 29 tasks, moves and reports tests |
| Filter on the due day only | design, which is done, is late on day 6 | 2 of the 29 |
| Sort the project's own list by due day, then filter it | the late lists are right, but afterwards tasks_of(P-1) is [T-4, T-1, T-2, T-5] | 0 of the 29 |
| Break ties by comparing ids letter by letter | T-10 then comes before T-9, so two late tasks due the same day swap | 0 of the 29 |

The last two pass every test. Each has a case in Practice, the checkpoints to try on your own design.

{{figure: map@late}}

Each call walks the project's tasks and sorts the late ones: a few hundred checks for a big project. Next, Bo asks how many of web's tasks are in todo, and Ann what she owns in both projects.

## Step 6: Read the other reports from what the tracker holds {#counts-owners}

Bo asks how many of web's tasks are still in todo. Ann asks for everything she owns, in web and in docs.

> Think first: Web holds design (done), build, test and launch (all three in todo); docs holds guide. The tasks were added in the order design, build, guide, test, launch, and Ann owns design, guide and launch. What do count_by_status(P-1, todo) and tasks_of_owner(ann) answer?

Both reports only read what the tracker holds. A count walks one project's list.

{{code: Tracker.countByStatus}}

A status nobody is in, a status that doesn't exist, and a missing project all count 0, with no check of their own.

A person's tasks walk the tracker's map of every task. That map keeps the order tasks were added, across projects: a Python dict does, and so does Java's LinkedHashMap, a map that keeps the order its keys went in.

{{code: Tracker.tasksOfOwner}}

The figure lists every task in the order added, then Ann's read from it two ways.

{{figure: owners}}

count_by_status(P-1, todo) is 3: build is back in todo, with test and launch. Done counts 1, and blocked 0. tasks_of_owner(ann) is [T-1, T-3, T-5], with guide between design and launch. Bo's is [T-2, T-4], build and test, and someone with no tasks gets [].

| Slip | What happens | Tests that fail |
|---|---|---|
| Count the status across every project | web's todo count is 4, with docs' guide in it | 1 of the 29 |
| Walk the projects one by one for a person's tasks | Ann gets [T-1, T-5, T-3] | 1 of the 29 |
| Leave done tasks out of a person's list | Ann gets [T-3, T-5], though we were told every status counts | 1 of the 29 |

A map from each owner to their task ids changes no answer, 0 of the 29. It is a second place to fill on every add, and safe only because an owner never changes.

{{figure: map@counts-owners}}

A person's list walks every task in every project. Next, Bo's test is waiting on another team. He wants it in a status called blocked, and the table refuses it.

## Step 7: Let the team add moves {#new-moves}

Bo's test is waiting on another team, so he wants a status called blocked, from todo and back. The table refused his move to blocked, and no method should have to change for it.

> Think first: Bo's move of test to blocked was refused. The team calls add_transition(todo, blocked), then add_transition(blocked, todo). What does Bo's move say now, and what code changes?

Adding a move is adding to the table. Workflow already has the method that does it, allow, which its constructor calls for the five built-in moves. Here is Workflow whole.

{{code: Workflow}}

allow refuses an empty name, the same name at both ends, and a move already allowed. Otherwise it gives the new status a row of its own, if it had none, and puts it in the old status's set. Python names the two statuses old and new; Java names them from and to.

A status the team didn't know becomes known by being part of a move, so there is no second list of statuses to keep in step. A transition is one allowed move. The tracker passes add_transition straight to allow, and TaskManager passes it to the tracker.

{{code: Tracker.addTransition}}

The figure shows the map before and after the team's two adds.

{{figure: two-adds}}

add_transition(todo, blocked) is true, and so is add_transition(blocked, todo). The same todo to blocked again is false. A move from qa, a new status, to qa itself is false, and so is one from an empty name to qa. Then Bo's move of test to blocked is true, a move from blocked to done is false, and web has one task in blocked.

The figure sorts the classes by what the team's moves do to them.

{{figure: twist-custom-statuses}}

Task, Change, the log and the reports don't change: they only read what moves left. move asks can_move as before. Tracker and TaskManager each gain an add_transition that passes the call on, and no method that existed changes. That is the **open-closed principle**: new behaviour comes in as new code or data, without changing code that already works.

| Slip | What happens | Tests that fail |
|---|---|---|
| A list of known statuses, the four built in, checked in move | test still can't go to blocked | 5 of all 38 tests |
| The five built-in moves as ifs in can_move, with add_transition changing nothing they read | every move the team adds is refused | 7 of the 38 |
| Each task keeps its own copy of the table, made when it is added | test was added before blocked existed, so its move is refused | 7 of the 38 |
| allow refuses a from-status nobody knows yet | adding qa to done before review to qa says false, though either end may be new | 0 of the 38 |

A known list that allow also fills changes no answer, 0 of the 38. It says the same as the table, kept in two places. The last slip passes every test, and a practice case catches it.

{{figure: map@new-moves}}

The table only grows: there is no call to take a move away. Next, Ann finds a mistake in design, and design is done. Nothing leaves done.

## Step 8: Reopen a task that is done {#reopen}

Ann finds a mistake in design after Bo moved it to done, so the team allows done to go back to todo. Design's three lines must stay.

> Think first: Design, due day 3, is done, with three lines in its log. The team calls add_transition(done, todo), and Ann moves design to todo. What do design's log and web's late list on day 7 say?

Nothing new is built: reopening follows from step 7. done's set was empty, and one add_transition fills it, so Ann's move of design to todo says true.

Old records are never rewritten. So the log keeps its three lines and adds done>todo by ann. The late list reads each task's status as it is now, not as it was.

{{figure: after-reopen}}

add_transition(done, todo) is true, and so is move(T-1, todo, ann). Then log(T-1) is [todo>in-progress by ann, in-progress>review by ann, review>done by bo, done>todo by ann]. Late on day 7, overdue(P-1, 7) is [T-4, T-1, T-2, T-5]: test, design, build and launch. Design, due day 3, comes second.

| Slip | What happens | Tests that fail |
|---|---|---|
| A check for done in move, so nothing can leave it | Ann's move of design to todo is refused even after the team allows it | 1 of all 38 tests |
| allow refuses any move out of done | the team's done to todo says false | 1 of the 38 |
| A task is late only while its status has moves out | a task moved to a status the team added with no moves out is never late | 1 of the 38 |

{{figure: map@reopen}}

The cost: late still means "not in done", word for word. A status the team puts after done, such as archived, counts as late. This is the final design.

## The final design {#final}

{{figure: map}}

Read the class diagram from the top. TaskManager passes every call to Tracker, which owns the projects, a map of every task by id, and the Workflow, and makes every check before anything changes.

A Task keeps its status and its list of Changes, and a Change never changes. Workflow knows only status words, never a task.

A sequence diagram puts each class in a column and draws each call as an arrow between them, in order from the top.

{{figure: one-move}}

{{fig:one-move}} follows Bo's move of design to done through every class. Later, log(T-1) asks each Change for its line, and the third is review>done by bo.

Everything lives in memory, so a restart loses every project, task and move. A database version would save the projects, the tasks with their Changes, and the table of moves with the team's additions.

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule: add_task, can_move, move, overdue and allow. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: ids, refusals, the moves, what's left out |
| 8 | Steps 1 and 2: projects, tasks and their ids |
| 12 | Steps 3 and 4: the table of moves and the log |
| 8 | Steps 5 and 6: the reports |
| 7 | Steps 7 and 8: the team's own moves |
| 5 | Two moves at once, or another change |

Say early that a refused request changes nothing, and that the record is written after the check and before the status. Trace Bo's refused tries and Ann's reopen aloud.

What each level should show:

{{levels}}

## Recap {#recap}

We followed Ann and Bo, and let each request break the design.

1. The nouns: a person is a name, and a Tracker keeps Projects and Tasks behind a thin TaskManager.
2. Bo's refused tries: check first, then number.
3. Ann's jump to done: a map from a status to the set that may follow it.
4. Bo's question: a Change written after the check, before the status.
5. The late list: a filter, then a sort that keeps ties.
6. Counts and Ann's tasks: reads over what the tracker holds.
7. Bo's blocked: a new move is a new row.
8. Ann's reopen: one more row, and a late list that reads the status now.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change an interviewer asks for, name the classes that change and the ones that don't first.

### Two people move one task at once {#two-movers}

"Ann and Bo move the same task at the same moment. What could go wrong?"

A thread is one line of work that runs alongside others. A lock lets one thread in at a time; a second call that wants it waits. The tests make one call at a time, so the reference has no lock.

Say Bo takes build to in-progress again. Then Ann moves it to review as Bo moves it to todo, on two threads.

{{figure: race}}

Both calls read in-progress and pass the table. Both write a line, so the log holds two moves from one status, and the status is whoever wrote last. Two adds at once can read the same size of the map and share one id.

The fix is one lock on Tracker, taken by every public method, reads included. A read without it could see a Change written and the status not yet set. Workflow is reached only through Tracker, so the same lock covers the table.

```java
synchronized boolean move(String task, String status, String by) {
    // the same body as before
}
```

```python
def move(self, task, status, by):
    with self.lock:
        ...  # the same body as before
```

Java's synchronized holds the object's lock for the whole method; Python's with block holds a threading.Lock made in the constructor. No Tracker method calls another, so no thread waits on itself.

{{figure: lock}}

With the lock, Bo's move waits, then finds build in review. Review to todo is not in the table, so it is refused.

### Bugs with moves of their own {#task-kinds}

"Bugs and features are different kinds of task, and a bug may go from done back to todo. How would you do that?"

{{figure: twist-task-kinds}}

A task gets a kind, and the Tracker keeps a Workflow for each kind; move asks the task's. Workflow's code doesn't change: the bug table is a second Workflow with one more allow.

With this change all 38 tests still pass. In a fresh run, build is a bug and goes to in-progress, review, done and back to todo. In that run design, a plain task, can't leave done.

add_task must take a kind, so Java needs a second addTask, since a Java argument can't have a default. add_transition must name a table.

### A task with subtasks {#subtasks}

"A task can have subtasks, and it can't move to done until all of them are. Where does that go?"

{{figure: twist-subtasks}}

The check can't live in Workflow, which sees only two status words. It goes in Tracker.move, beside the other checks: refuse done while any subtask isn't done. The Tracker keeps the links from a task to its subtasks.

A Task doesn't hold its project, so add_subtask finds the parent's project by walking the projects, then calls add_task there. With this change all 38 tests pass. In a fresh run, launch's move to done is refused until its subtask is done.

### People who watch a task {#watchers}

"People can watch a task and should hear about each move. What do you add?"

{{figure: twist-watchers}}

watch(task, person) keeps who watches what in the Tracker, and refuses a missing task, an empty name or the same person twice. After move writes its record, it hands the record's line to each watcher of that task.

With this change all 38 tests pass. Ann watches build in a fresh run. Bo's moves to in-progress and back to todo reach her, and his refused move to done doesn't, since a refusal writes no record.

The Tracker needn't know who listens. Put the listeners behind an interface with one method that takes a line, so a mail sender and a screen can both listen.

### Taking back the last move {#undo}

"The last move of a task must be undoable. What do you keep?"

{{figure: twist-undo}}

The last Change already holds the old status, so nothing more needs keeping. There are two ways to take it back, so say which.

As a new move, checked and logged: build's last move, in-progress>todo by bo, is taken back by moving to in-progress, which writes todo>in-progress by bo. In a fresh run, design's last move is review>done by bo, and it can't be: done has nothing back to review.

As a removal: drop the last record and set the old status, so design is back in review with two lines. Ask who may do either.

### What each call costs {#costs}

Reads by id are one lookup. overdue and count_by_status walk one project, and tasks_of_owner every task. Say a team has a few thousand tasks: a few thousand checks a call, too few to matter. With far more, keep step 6's map from each owner to their ids.

Counts kept for each project and status would make count_by_status one lookup. But move would then need the task's project, which a Task doesn't hold.

### In a machine coding round {#coding-round}

A machine coding round is an interview format where you write working code that runs, in about two hours. Write a file for each class: TaskManager, Tracker, Workflow, and the records Project, Task and Change. Python keeps the three records in models.py.

{{timeplan}}

Build projects and ids first, then the table and the log, the reports, and added moves last. Keep time to run Ann's and Bo's day. The reviewer asks where a new status goes, and why there is no Person class.

### In an implementation round {#stage-by-stage}

An implementation round is an interview format where the work comes in stages, each tested before the next.

**Tasks** is steps 1 and 2: watch refused tries using ids. **Moves** is steps 3 and 4: skipping, staying put, and a refused move's line. **Reports** is steps 5 and 6: a task due today, and ties. **Flows** is steps 7 and 8: a new status, and a move out of done.

Only the empty string is refused, so a title of one space counts, in both languages. Java throws on a null string; no test sends one. A due day is a long in Java, since one test uses a day past two billion, which an int can't hold.

No test catches sorting the project's own list, ties by ids compared letter by letter, refusing blank names, or refusing a from-status nobody knows yet. Check those yourself.
