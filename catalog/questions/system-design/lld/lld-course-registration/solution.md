## The question {#question}

Design course registration for a university. Courses have a fixed number of seats, and students enrol in them. A course may need another completed first, and two that meet at once can't both be taken.

A full course keeps a waitlist, a line of students waiting for a seat, and a freed seat goes to the next student in line who still qualifies.

We'll follow one term at one university, with four courses and six students: Ann, Bo, Cy, Di, Eve and Fay. A day is a number from 1 (Monday) to 5. A time is a minute of the day: 540 minutes is 9 hours, so 9:00, and 600 is 10:00.

{{figure: term}}

{{fig:term}} shows the term before the first call. Look at the meets column: three courses meet on Monday morning, and CS102 on Tuesday.

1. CS101 has 2 seats. Ann and Bo take them, and Cy is turned away.
2. Cy takes PH101 and MA101 instead.
3. Di completed CS101 last year, and takes CS102, which needs it.
4. Eve and Fay join CS101's waitlist, and Ann drops CS101.
5. Later a credit cap of 9 arrives, and CS102 is set to 4 credits.

Here's one problem to keep in mind. Eve waits first for CS101, then enrols in MA101, which meets at the same time. Fay waits behind her.

When Ann drops CS101, who gets the seat? Step 8 answers it.

Your code is checked by a fixed set of tests. They call one class, Registrar, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a course and a student, and what does a bad request do? | A course has a code that isn't empty or taken, and 1 seat or more. A student is any name that isn't empty. A bad request returns false, -1, an empty list or a word, and changes nothing any call can read. Nothing throws. |
| How does enrol say what happened? | One word. The first that applies wins: invalid-student, unknown-course, already-enrolled, the rules for prerequisites and clashes, full, then enrolled. |
| What counts as meeting a prerequisite? | Having completed every course the course needs. Being enrolled in one doesn't count, and a prerequisite's own prerequisites aren't read. |
| When do two courses clash? | A course meets once a week at most: a day from 1 to 5, and a start and end minute. Two clash on the same day when they share a minute; back to back is fine. No meeting time, no clash. |
| What if a course is full? | A student can join its waitlist, first come, first served. Waiting blocks nothing. A freed seat goes to the first waiting student who still passes the rules; one who doesn't keeps their place. |
| How do credits work? | Every course is 3 credits unless set, from 1 to 12. A student's load is the credits of the courses they hold. A cap is checked after clashes and before seats. Lowering it removes nobody. |
| How big is it, and can calls come at once? | Hundreds of courses and a few thousand students, each taking a handful, in memory in one process. A thousand may press enrol in the first minute, about 17 calls a second, since 1000 / 60 is about 17. A waitlist has no limit on its length. The tests make one call at a time. |
| One term, or many? | One term, so each code is one course. |

These are the calls the tests make. Names are written the Java way here; Python spells them in snake_case, such as seats_left.

| Call | Takes | Returns; when refused |
|---|---|---|
| addCourse | code, seats | true; false |
| enrol, joinWaitlist | student, code | enrolled or waitlisted; a word that says why not |
| seatsLeft | code | the free seats; -1 |
| roster, waitlist | code | the students, in the order they came; an empty list |
| enrolledIn | student | the student's codes, in alphabetical order; an empty list |
| setSlot | code, day, start, end | true; false |
| addPrerequisite | code, required | true; false |
| complete, drop | student, code | true; false |
| setCredits | code, credits | true; false |
| setCreditCap | cap | nothing |

The refusal words are invalid-student, unknown-course, already-enrolled, missing-prerequisite, clash, credit-cap and full. joinWaitlist adds already-waiting and not-full.

No course may hold more students than its seats, even when many enrol at once. enrol never takes a seat that clashes with the times at that moment. A later setSlot or addPrerequisite changes nothing already held, as lowering the cap removes nobody. The tested code makes one call at a time; step 10 adds the lock a rush needs. A credit cap, and later rules, must arrive without changing enrol, the waitlist or promotion.

Grades, fees and rooms are out. Everything is in memory, and a restart loses it.

## Step 1: Give each course its seats and its roster {#seats}

CS101 has 2 seats. Ann asks for one, then Bo, then Cy. Cy must be turned away, and nothing yet knows how many seats are taken.

> Think first: CS101 has two seats, and Ann and Bo hold them. What does seats_left say, and where does that number come from?

{{fig:nouns}} says what each noun of the prompt becomes. Look at course: the seat limit belongs to it, so we start there.

{{figure: nouns}}

A Course keeps its code, its seats, and its roster, the students holding a seat. The roster is a list, kept in the order they came. Whether a course is full is worked out, not stored: the roster's length is at least the seats. Seats left is the seats minus that length.

{{code: Course.isFull}}

{{code: Course.seatsLeft}}

| Option | Verdict |
|---|---|
| A counter of seats left, lowered at each enrol | Works at a cost: it says what the roster's length says, so every change must touch both, and one missed change makes them disagree |
| A Seat object for each seat, marked taken | Works at a cost: CS101's two seats are the same to everyone; a student gets a place, not a numbered seat |
| A roster list, and the count worked out from its length | Our pick |

A term does nothing yet, since there is one. Something must keep the courses by code; step 3 brings it. addCourse refuses an empty code, fewer than 1 seat, or a code already taken. For now, enrol seats a student while the course isn't full.

{{figure: roster}}

{{fig:roster}} follows CS101's two places. Look at the last row: Cy is turned away and the roster doesn't change.

| Call | Returns |
|---|---|
| add CS101 with 2 seats; CS101 again, with 5 | true; false |
| add an empty code; MA101 with 0 seats | false; false |
| Ann, Bo, then Cy enrol in CS101 | enrolled, enrolled, full |
| seatsLeft CS101; roster CS101 | 0; Ann, Bo |
| seatsLeft ZZ, never added; roster ZZ | -1; an empty list |

This is the class diagram. It grows with each step; look at the newest box.

{{figure: map@seats}}

The cost: checking full and seating are two moments. With one call at a time nothing comes between them; step 10 comes back to it.

Cy, turned away, takes PH101 and MA101. Asked which courses Cy holds, nothing can answer but every roster.

## Step 2: Let each student keep the courses they hold {#students}

enrolledIn("Cy") must list Cy's courses in alphabetical order. She enrols in PH101 and then MA101. With only rosters, answering means reading every one of hundreds of courses.

> Think first: What is an enrolment in this design, and which two lists must agree about it?

A Student keeps a name and a list of the courses they are enrolled in: the Course objects themselves, not their codes. Step 3's class makes a student the first time it sees a name.

| Option | Verdict |
|---|---|
| Read every roster for the student's name | Works at a cost: one question about one student reads hundreds of courses |
| An Enrolment object for each pair, kept in one list | Works at a cost: it repeats what the roster and the student's list hold, and finding either side reads the whole list |
| Each student keeps a list of their courses | Our pick |

Now an enrolment needs no class of its own. It is the student in the course's roster and the course in the student's list. Each side answers its own question.

{{figure: two-lists}}

{{fig:two-lists}} shows Cy on both sides. Look at her own list: it holds PH101 first, the order she came, and enrolledIn sorts the codes only when asked.

Cy's two enrols both say enrolled. enrolledIn gives MA101, PH101 for Cy, CS101 for Ann, and an empty list for Zed, never seen.

{{figure: map@students}}

The cost: two lists hold each enrolment, so they must change together, in one place.

Nothing yet writes both lists together, or says why a request was refused.

## Step 3: Answer every enrol with one word {#enrol}

Ann asks for CS101 again, and it is full. Is she told already-enrolled or full? An empty name and a code never added, MA9, need answers too.

> Think first: Ann holds a seat in CS101, which is full, and asks again. Which word does she get, and what has changed?

A Registry keeps every course in a map by code, a lookup from each code to its course. A second map holds every student by name. It is the one place an enrolment happens.

{{code: Registry.addCourse}}

enrol answers one word, and the first that applies wins: invalid-student, unknown-course, already-enrolled, full, enrolled. Here is its first form; step 6 shows its last.

```java
String enrol(String name, String code) {
    if (name.isEmpty()) return "invalid-student";
    Course course = courses.get(code);
    if (course == null) return "unknown-course";
    Student student = studentOf(name);
    if (student.enrolled.contains(course)) return "already-enrolled";
    if (course.isFull()) return "full";
    seat(student, course);
    return "enrolled";
}
```

```python
def enrol(self, name, code):
    if not name:
        return "invalid-student"
    course = self.courses.get(code)
    if course is None:
        return "unknown-course"
    student = self._student_of(name)
    if course in student.enrolled:
        return "already-enrolled"
    if course.is_full():
        return "full"
    self._seat(student, course)
    return "enrolled"
```

studentOf finds a student by name, or makes an empty record. seat adds the student to the roster and the course to the student's list, together.

Every refusal returns before the roster or any student's courses change, so a refused enrol changes nothing any call can read. A new name turned away still gets an empty record, but enrolledIn gives an empty list either way.

{{figure: answers@enrol}}

{{fig:answers}} is the ladder enrol climbs, top to bottom. Look at already-enrolled: it sits above full, so Ann hears that she holds the course.

| Option | Verdict |
|---|---|
| Seat the student first, and undo on a refusal | Breaks: a refusal has already touched both lists, each needs its own undo, and one forgotten undo costs a seat |
| Check full before already-enrolled | Breaks: Ann would be told full about a course she holds |
| Throw an error for an empty name | Breaks: we were told nothing throws |
| Run every check, then change both lists in one method | Our pick |

{{figure: enrol-flow}}

{{fig:enrol-flow}} follows Ann's first enrol, the morning she took her seat. Look at messages 6 and 7: the only writes to the roster and Ann's list, both inside seat.

So Ann hears already-enrolled. An empty name gets invalid-student, Bo asking for MA9 gets unknown-course, and Cy asking again gets full.

The tests call one class, Registrar. It passes every call to the registry and holds no rule of its own. That's a **facade**: one small class in front that passes calls on, so the classes behind it can change.

{{code: Registrar.enrol}}

The other twelve calls pass on the same way.

{{figure: map@enrol}}

The cost: every call passes through one more class, and the order of answers is now what students hear.

CS102 needs CS101 completed first. Nothing records what a student has completed.

## Step 4: Refuse a student missing a prerequisite {#completed}

CS102 needs CS101 first. Ann is in CS101 this term but hasn't completed it. Di completed it last year. Only Di may enrol.

> Think first: Ann is enrolled in CS101 and asks for CS102, which needs it. What does she hear, and why?

A prerequisite is a course that must be completed first. A Course keeps the codes it needs, in a list. A Student keeps the codes they have completed, in a set, a collection with no repeats. Di's set holds CS101.

addPrerequisite refuses an unknown code on either side, a course needing itself, or a pair already listed.

{{code: Registry.addPrerequisite}}

complete refuses an empty name, an unknown course, or a code already recorded.

{{code: Registry.complete}}

Whether a student may take a course is a question about one student and one course, and a credit cap is coming. So the check is a class of its own, Prerequisites, with one method, check. It returns missing-prerequisite or nothing.

{{code: Prerequisites.check}}

enrol asks this rule after already-enrolled and before full. Only completed codes count, and only the course's own list is read.

{{figure: prerequisite}}

{{fig:prerequisite}} puts Ann and Di side by side. Look at Ann's row: enrolled in CS101 now, completed nothing.

| Option | Verdict |
|---|---|
| Being enrolled in CS101 is enough | Breaks: we were told only completed courses count |
| Follow each prerequisite's own prerequisites too | Breaks: we were told only the course's own list is read |
| Write the check as an if inside enrol | Works at a cost: the credit cap would be one more edit to enrol |
| A rule class with one method, check | Our pick |

| Call | Returns |
|---|---|
| add CS102 with 2 seats; CS102 needs CS101; again | true; true; false |
| CS102 needs CS102; CS102 needs ZZ | false; false |
| Ann asks for CS102 | missing-prerequisite |
| Di completed CS101; again; Di completed ZZ | true; false; false |
| Di asks for CS102 | enrolled |

{{figure: map@completed}}

The cost: one more call in every enrol, and one set lookup for each code the course needs.

Courses meet at set times. Nothing yet knows when a course meets, so nothing can refuse two at once.

## Step 5: Say when two meeting times clash {#times}

On Monday CS101 meets from minute 540 to 600, MA101 from 480 to 570, and PH101 from 600 to 660. Which of them can one student take together? Nothing yet can say.

> Think first: CS101 ends at minute 600 and PH101 starts at 600 on the same day. Do they clash, and how does the code decide?

A Slot holds a day from 1 to 5, and a start and end minute. It is a small value, replaced whole: frozen in Python, final in Java. setSlot gives a course one, replacing any earlier one. It refuses an unknown course, a day outside 1 to 5, a start below 0, a start not before the end, or an end past 1440, which is 24 x 60, the end of the day.

{{code: Registry.setSlot}}

The end minute isn't taken, so 540 to 600 is free from 600 on. That's a **half-open interval**: a range that holds its start minute but not its end minute. CS101 occupies minutes 540 to 599; at 600 PH101 may start.

Two meeting times clash when they are on the same day and each starts before the other ends. That needs no special case for back to back: PH101 doesn't start before CS101 ends.

{{code: Slot.clashes}}

{{figure: timetable}}

{{fig:timetable}} lays the three courses on Monday's minutes. Look at the shared band: CS101 and MA101 share 540 to 570, and CS101 and PH101 only touch at 600.

| Pair | Clash? | Why |
|---|---|---|
| CS101 and MA101 | yes | 540 is before 570, and 480 is before 600 |
| CS101 and PH101 | no | PH101's 600 isn't before CS101's end, 600 |
| MA101 and PH101 | no | 600 isn't before 570 |
| CS101 and CS102 | no | another day |

| Option | Verdict |
|---|---|
| Count the end minute as taken | Breaks: CS101 and PH101 would clash at 600, though back to back is fine |
| Compare the start times | Breaks: MA101 starts at 480 and CS101 at 540, yet they share 540 to 570 |
| Same day, and each starts before the other ends | Our pick |

The term's four times each get true; a day of 6 gets false.

{{figure: map@times}}

The cost: two comparisons a pair. A course meets once a week; two meetings would make a Slot a list.

Cy holds MA101 and asks for CS101, which is full and clashes. Two checks can now say no. Which word wins?

## Step 6: Run the rules in order, and the seat last {#chain}

Cy holds MA101 and asks for CS101. CS101 is full, and it clashes with MA101. The brief says the rules come before the seat, so she must hear clash.

> Think first: CS101 is full and Cy clashes with it. Which word does she get, and which part of the code decides that?

NoClash is a second rule. It returns clash when the course's meeting time clashes with any course the student holds, skipping courses with none.

{{code: NoClash.check}}

Two rules now answer the same question. An interface is a list of methods a class promises to have. In Java both implement one, Rule, whose only method is check.

```java
interface Rule {
    String check(Student student, Course course);
}
```

```python
"""Python needs no interface. Prerequisites, NoClash and the rules to come
each have check(student, course), and that is enough."""
```

A RuleChain holds the rules in order and returns the first refusal, or nothing. It knows none of them by name.

{{code: RuleChain.firstRefusal}}

The registry builds the list once. So far it is Prerequisites then NoClash; step 9 puts the cap third. That list is the order students hear. A list of small checks run in order, where the first to refuse answers, is a simple **chain of responsibility**.

enrol now reads: already-enrolled, the chain, then full, then seat.

{{code: Registry.enrol}}

{{figure: answers@chain}}

{{fig:answers}} now has the two rules in the middle. Look at where they sit: above full, so a full course still says why a student can't take it.

{{figure: chain}}

{{fig:chain}} passes Cy's request down the rules. Look at the seat: the chain stopped at NoClash, so nothing asked whether CS101 is full.

| Option | Verdict |
|---|---|
| One more if in enrol | Works at a cost: every new rule is an edit to the method every request goes through |
| Each rule returns true or false | Breaks: Cy would hear no, but not why |
| Check the seat first, since it is cheapest | Breaks: Cy would hear full and never learn that she clashes |
| Each rule a class returning a word or nothing, run in order | Our pick |

| Call | Returns |
|---|---|
| Cy asks for CS101 | clash, though it is full too |
| Ann asks for MA101; then PH101 | clash; enrolled, back to back |
| Bo asks for CS102 | missing-prerequisite, the first rule's word |

{{figure: map@chain}}

The cost: the list's order, fixed in the registry's constructor, is what students hear.

CS101 is full, and Eve and Fay want it. Turned away, they have no way to be next.

## Step 7: Keep a waitlist for a full course {#waitlist}

Eve and Fay want CS101, which is full. They must be able to wait for a seat, in the order they ask, and only if they could take it.

> Think first: Eve waits for CS101 and then asks for MA101, which meets at the same time. What does she hear, and why?

A course keeps a waitlist (a list called waiting in the code), the students waiting for a seat. It is served **FIFO**: first in, first out.

joinWaitlist answers one word, and the first that applies wins: invalid-student, unknown-course, already-enrolled, already-waiting, then the same chain enrol asks. Then not-full if a seat is free, and waitlisted when the student goes on the end.

{{code: Registry.joinWaitlist}}

Not-full changes nothing: the student should enrol.

Waiting isn't enrolling. A waiting student is on the course's waitlist, but the course isn't in their own list. The rules read only that list, so a waitlist place blocks no clash.

{{figure: waitlist}}

{{fig:waitlist}} runs the joins, a call a row. Look at Cy's row: the join asks the chain, so she hears clash and takes no place.

| Option | Verdict |
|---|---|
| Let anyone join, and check the rules when a seat frees | Breaks: we were told a join answers clash or missing-prerequisite; Cy would hold a place she can't use |
| Count waiting as enrolled when checking clashes | Breaks: we were told waiting blocks nothing; Eve could not take MA101 |
| A Waitlist class of its own | Works at a cost: a list already keeps the order; a class that can't ask the rules adds a box and no behaviour |
| A list on the course, joined through the same chain | Our pick |

Eve then enrols in MA101 and hears enrolled, leaving MA101 1 seat.

{{figure: map@waitlist}}

The cost: the rules ran when Eve joined, but what she holds can change while she waits. She now clashes with the course she waits for.

Ann drops CS101. Eve is first, and holds MA101. Who gets the seat?

## Step 8: Give a freed seat to the first who still qualifies {#promote}

Ann drops CS101. Eve is first in the waitlist, but she holds MA101 now, which clashes with CS101. Fay is behind her.

> Think first: Ann drops CS101. Eve is first but now clashes, and Fay is second. Who gets the seat, and where is Eve after?

drop takes the student out of both lists, then walks the waitlist from the front. A student who only waits loses the place and frees no seat. Anything else returns false, as when Eve drops PH101, which she neither holds nor waits for.

{{code: Registry.drop}}

Each waiting student the same chain lets in takes a free seat and leaves the waitlist. That's a promotion. One the chain refuses is skipped and keeps their place.

{{code: Registry.fillSeats}}

The walk reads a copy of the waitlist, because seating a student changes the real one. A student who enrols in a course they wait for leaves its waitlist, since seat takes them off it.

{{code: Registry.seat}}

The walk stops when the course is full. It seats more than one only if skipped students left seats free.

{{figure: promotion}}

{{fig:promotion}} follows CS101 through four calls. Look at the third row: Eve's clash is gone, yet the seat stays free, since nothing walks the waitlist then.

| Call | What happens | Roster after | Waitlist after |
|---|---|---|---|
| Ann drops CS101 | true. Eve is skipped, Fay is seated: 0 left | Bo, Fay | Eve |
| Bo drops CS101 | true. Eve is skipped again: 1 left | Fay | Eve |
| Eve drops MA101 | true. CS101 still has 1 left | Fay | Eve |
| Bo joins CS101 | not-full, so he could enrol ahead of her | Fay | Eve |
| Eve enrols in CS101 | enrolled; her place goes | Fay, Eve | nobody |

That answers the problem from the start: Fay gets the seat, and Eve keeps her place at the front. Had Bo enrolled before Eve, he would have taken the seat; we ran that too.

We ran the wrong walks below by changing only fillSeats in the reference.

| Option | Verdict |
|---|---|
| Seat the front without asking the rules | Breaks: Eve gets CS101 while she holds MA101, two courses that clash |
| Take a skipped student off the waitlist | Breaks: Eve loses her place at the front. When her clash goes and a later drop frees a seat, the walk finds nobody waiting |
| Stop at the first student who fails | Breaks: Fay, who qualifies, waits behind Eve, and the seat stays free |
| Walk the waitlist itself, not a copy | Breaks: in Java, seating Fay takes her out mid-walk, and the next turn of the loop throws a ConcurrentModificationException. Python doesn't throw, but its loop skips the student after any it removes. With Eve, Fay, Gus, removing Fay while the loop is at her index makes it jump over Gus. Here nobody follows Fay, so the answer matches by luck |
| Walk a copy from the front, skip whoever the chain refuses | Our pick |

{{figure: map@promote}}

The cost: a seat nobody in the waitlist can take stays free, and whoever calls enrol next takes it. And the waitlist has no limit, so one drop may ask the chain about every student waiting.

The brief adds a credit cap. Where does it go?

## Step 9: Add the credit cap as one more rule {#credits}

A student may now hold at most a cap of credits. The registrar sets a cap of 9 and makes CS102 worth 4. Di holds CS102 and asks for PH101, then MA101. The term carries on from step 8: CS101 is full again with Fay and Eve, and Cy and Ann hold PH101.

> Think first: Di holds CS102 and PH101 at 3 credits each under a cap of 9, and asks for MA101, 3 credits. Does she get it, and which class decides?

A course is worth 3 credits until setCredits sets 1 to 12.

{{code: Registry.setCredits}}

A student's load is the credits of the courses they hold, added up when asked. So a change to a course's credits is seen at once.

{{code: Student.creditLoad}}

CreditCap is a third rule. It returns credit-cap when the load plus the course's credits would pass the cap. A cap below 1 means none, which is how it starts.

{{code: CreditCap.check}}

{{code: CreditCap.setCap}}

The registry puts it third, and keeps a handle on it for setCreditCap.

```java
private final CreditCap creditCap = new CreditCap();
private final RuleChain rules = new RuleChain(List.of(new Prerequisites(), new NoClash(), creditCap));
```

```python
self.credit_cap = CreditCap()
self.rules = RuleChain([Prerequisites(), NoClash(), self.credit_cap])
```

enrol, joinWaitlist and the walk all ask the chain, so the cap reaches all three unchanged.

{{figure: answers@credits}}

{{fig:answers}} is now whole. Look at credit-cap: after clash, before full.

Di starts with CS102 at 3 credits, so her load is 3. setCredits for MA101 to 0 or 13 gets false. Here is Di's afternoon, a call a row.

| Call | Load before | Sum | Returns | Load after |
|---|---|---|---|---|
| CS102 set to 4; cap set to 9 | 3 | | true | 4 |
| Di asks for PH101 | 4 | 4 + 3 = 7, not past 9 | enrolled | 7 |
| Di asks for MA101 | 7 | 7 + 3 = 10, past 9 | credit-cap | 7 |
| CS102 set back to 3 | 7 | 3 + 3 = 6 | true | 6 |
| Di asks for MA101 | 6 | 6 + 3 = 9, exactly the cap | enrolled | 9 |
| cap set to 6, then Di drops MA101 | 9 | | true | 6 |
| Di asks for MA101; joins full CS101 | 6 | 6 + 3 = 9, past 6 | credit-cap; credit-cap | 6 |
| cap set to 0, then Di asks for MA101 | 6 | no cap | enrolled | 9 |

{{figure: cap}}

{{fig:cap}} draws Di's load after each call. Look at the red bar, the tall one at 10: the load MA101 would have made, so it never happens.

Under a cap of 6, Di kept her 9: rules run only when a student takes one more course.

| Option | Verdict |
|---|---|
| Keep a running load on the student | Breaks: setCredits on CS102 changes Di's load with no call to her; a stored 7 would refuse MA101 when 6 plus 3 fits |
| Check the cap after the seat | Breaks: we were told it comes before full and not-full; Di would wait for a seat the cap never lets her take |
| A third rule in the chain, the load added up when asked | Our pick |

{{figure: twist-credit-cap}}

{{fig:twist-credit-cap}} shows what the cap touched. Look at the changed row: Course, Student, Registry and Registrar, not one class.

{{figure: map@credits}}

The cost: the load is added up at every check, over a handful of courses.

Every stage is done. But when registration opens, a thousand students press enrol in the same minute.

## Step 10: Let one call at a time change the registry {#rush}

Go back to the first morning. Ann holds one of CS101's two seats. Bo and Cy press enrol at the same moment, from two phones. Each call runs on its own thread, one line of work running beside another, so both can be inside the registry at once.

> Think first: Bo and Cy press enrol on CS101's last seat at the same moment. What can our code do, and what stops it?

No test can make two calls overlap, so this step has none, and a round that runs the tests can skip it. A lock lets one call at a time run the code it guards, and the others wait. The reference solution, our model code, has no lock. These values come from running its pieces (the chain, isFull and seat) in the order shown.

{{figure: race}}

{{fig:race}} shows the two calls with nothing between them. Look at the replies: both hear that the rules pass and CS101 isn't full. Both are seated, and the roster says Ann, Bo, Cy, with -1 seats left.

That's a **race condition**: a result that depends on which of two calls gets where first. The check and the change must be one step that no other call can split. A lock does that.

A lock for each course isn't enough, since NoClash and the cap read the student's own list. We ran the next case on a registrar of its own, with the term's meeting times and Ann holding nothing.

{{figure: race-student}}

{{fig:race-student}} shows Ann pressing enrol on CS101 and MA101 from two tabs. Look at what each tab reads: her empty list, so both pass NoClash, and she ends with two courses that clash.

| Option | Verdict |
|---|---|
| A lock for each course | Breaks: Ann's two tabs take two locks, and she holds CS101 and MA101 |
| A version number on each course, checked as the seat is written | Breaks: the same; Ann's two enrols write two courses, and her list is never checked again |
| A lock for each course and each student, in a fixed order | Works at a cost: a drop holds a course, then must seat a waiting student; Go deeper |
| One lock on the registry, taken in every public method | Our pick |

Put one lock on Registry, and take it around step 6's enrol. In Java it is a ReentrantLock, a lock the thread holding it may take again.

```java
private final ReentrantLock lock = new ReentrantLock();

String enrol(String name, String code) {
    lock.lock();
    try {
        return enrolUnlocked(name, code);  // step 6's enrol, renamed
    } finally {
        lock.unlock();
    }
}
```

```python
def enrol(self, name, code):
    with self.lock:  # self.lock = threading.Lock(), made in __init__
        return self.enrol_unlocked(name, code)  # step 6's enrol, renamed
```

Every public method of the registry takes the same lock, the reads too: roster walks a list a drop may be changing. None calls another, which matters in Python: a thread that already holds a threading.Lock and asks again waits forever. Only the registry changes a course or a student, so nothing else needs a lock.

Locking only the line that seats breaks: both calls have heard CS101 isn't full by then. Python's global interpreter lock, which runs one thread's Python at a time, can still switch threads between the check and the seat.

{{figure: race-locked}}

{{fig:race-locked}} runs the same calls with the lock. Look at Cy's call: it waits, then finds CS101 full. With the lock, Ann's two tabs give enrolled and then clash.

{{figure: map@rush}}

The cost: calls take turns across every course. At about 17 calls a second, each holds the lock for a handful of courses and at most one waitlist, in memory, so the calls wait very little. A waitlist has no limit, so a drop's walk is the longest call.

## The final design {#final}

{{figure: map}}

Read it from the top. Registrar passes every call on, and Registry is the one place an enrolment changes.

{{figure: di-enrols}}

{{fig:di-enrols}} is Di's enrol in PH101 under the cap. Follow it from Registrar, down the three rules, to the seat and back.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the words and their order, completed not enrolled, back to back |
| 10 | Steps 1 to 3: courses, students, the registry and enrol's words |
| 10 | Steps 4 to 6: prerequisites, meeting times, the chain |
| 10 | Steps 7 and 8: the waitlist and promotion |
| 5 | Step 9: the credit cap |
| 5 | Step 10, or a change from Go deeper |

Write enrol, firstRefusal, clashes and fillSeats in full. If time runs short, speak the rules, but trace Ann's drop.

What each level should show:

{{levels}}

## Recap {#recap}

Each request of the term broke the design once.

1. Cy turned away: a course keeps a roster.
2. Cy's two courses: each student keeps a list.
3. Ann asking twice: one word, and seat is the only write to a roster or a student's list in enrol.
4. CS102: Prerequisites is a rule.
5. Monday: Slot says when two times clash.
6. Cy at full CS101: the rules in a list, the seat last.
7. Eve and Fay: a waitlist joined through the chain.
8. Ann's drop: the walk skips Eve and seats Fay.
9. The cap: a third rule.
10. Bo and Cy together: one lock on the registry.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Locks for each course, or a version to retry {#finer-locks}

"One lock is too coarse. What would you do instead?"

{{figure: finer-locks}}

Look at the drop's row. Give each course and each student a lock, always the student's first. A drop that would seat Fay holds Bo's and CS101's, so it lets both go, takes Fay's then CS101's, and checks the seat again.

Or use optimistic locking: take no lock, and check for changes at the end. Each course and student keeps a version, a count raised at every change. Write only if neither version changed, else retry. A rush on one seat retries a lot.

### A seat the waitlist could not take {#free-seat}

"After Bo's drop, CS101 has a free seat and Eve waits. What could you change?"

{{figure: free-seat}}

Look at the last row: calls that change who qualifies. Each could walk the waitlist again, asking the same chain. The rules, Course and Student stay.

### The same course in every term {#terms}

"Courses now run every term, and the same code is offered again. What changes?"

{{figure: twist-terms}}

Look at the new box: an Offering, a course in one term, keeps the seats, roster, waitlist and meeting time. Course keeps the code, credits and prerequisites.

A student holds offerings, but completed codes stay the same in every term. Registrar's calls take a term, and the rules stay.

### A course only for second-year students {#year-rule}

"Some courses are open only to second-year students and above. How do you add that?"

{{figure: twist-new-rule}}

Look at the changed row: enrol isn't in it. Student gains a year, Course the least year it takes, and the registry's list gains a new rule. Its place in the list is what a refused student hears.

### Tell a student who gets a seat {#notify}

"A student who is promoted from the waitlist should be told. Where does that go?"

{{figure: twist-notify}}

Look at the new box: a listener, an interface with one method, told when the walk seats a student. The registry collects the promoted students and calls each listener once it has let go of its lock. It never knows what a message is.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run: a Java file for each class, and four Python files, with Registrar in `solution.py`.

{{timeplan}}

Get seats and the words right first, then the rules, the waitlist, and the cap last. Leave time for a demo of Ann's drop.

### In an implementation round {#stage-by-stage}

Seats is steps 1 to 3, rules steps 4 to 6, the waitlist steps 7 and 8, and credits step 9. Step 10 has no stage and may be skipped. The tests that catch people check these. A turned-away student uses no seat, and already-enrolled comes before full. Enrolled isn't completed, and back to back is fine. A full course still says clash, a skipped student keeps their place, and a load may reach the cap exactly.
