## The question {#question}

Design the classes that decide who may do what. A check names a user, a file and an action, such as "may Maya read the roadmap?", and the answer is allow or deny. Users hold roles, and roles say what their holders may do. On top of the roles sit rules that look at details known only when the check is made.

We'll follow one small company. It keeps three files: the roadmap, the budget, and Maya's meeting notes.

Maya is staff, and staff may read the roadmap. Leo is a lead: leads edit the budget, and also do everything staff do. Zoe is the auditor, and reads every file. Maya owns her notes, so she may edit them.

Every night a backup runs from 22:00 to 06:00, and nobody may edit anything while it runs. {{fig:office}} shows the whole company before anyone asks for anything.

{{figure: office}}

Here's one problem to keep in mind. At 23:00 Maya opens her own notes to edit them. The owner rule says yes. The backup rule says no.

Which one wins? And would the answer change if the two rules had been added in the other order? Step 8 answers it.

{{figure: late-edit}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What is a user, and what is a file? Must they be created? | Both are only names, compared exactly. A name is a user once it's used. Nothing needs creating. |
| Can one grant cover many files or actions? | Yes: `*` as the file or the action means any. A `*` written in a check is only text. |
| Which way do grants travel between roles? Can a role have several parents? | A role gets everything its parents have, and their parents'. Never the other way. Several parents are fine; a loop is refused. |
| What do the rules look at? | Two kinds for now: whether the person asking owns the file, and the time of day. Expect more kinds later. |
| What if one rule allows and another denies? | Settle it the same way every time, whatever order the rules were added in. And say what decided. |
| When does a change to roles count? | On the very next check. Checks must stay fast while roles change. |
| What happens to a bad request, such as an empty name or a role that doesn't exist? | Nothing throws. It changes nothing, and the call returns false. |
| Where does the time come from? | It's passed in, in whole minutes. A plain check uses 0, which is midnight. |

This is **role-based access control**: what a user may do comes from the roles they hold, not from grants of their own. The rules add a second way to answer, from details of the request. So we build five things.

- Roles grant an action on a file, and users hold roles.
- A role inherits everything its parents grant.
- Rules look at the owner and the time of day, and allow or deny.
- A check answers allow or deny, and says what decided it.
- Grants, links, roles and a user's roles can be taken away, and the next check is right at once.

Five promises sit above them.

- A check is deny unless something says yes.
- The same calls always give the same answer, in whatever order things were added.
- Checks stay fast while roles change, and never answer from old data.
- A new kind of rule is a new class, with Rule and Decider.decide left alone.
- A bad request changes nothing and never throws.

We leave out logins, passwords and sessions: the name given to a check is trusted. There are no groups of users, only roles, and nothing is stored on disk.

The question hands us one class, AccessControl, the only one callers talk to. Every class behind it is ours to choose.

## Step 1: Give permissions to roles {#roles}

Maya joins as staff and asks to read the roadmap. No code knows what staff may do, or that Maya is staff, so there's no answer at all.

> Think first: Maya holds staff, and staff may read the roadmap. What should a check answer for everything else, and why?

The prompt is full of nouns: user, role, resource, action, permission. It's tempting to draw a class for each. Give a class only to a noun that has something to keep.

{{figure: nouns}}

Ask what a User object could do that the text "maya" can't. Nothing: a user only asks. A file is a name too, and so is an action.

A role does keep something. It keeps what its holders may do. So the design starts as one class, Role, with a name and a set of grants. Each grant is a pair: a file and an action, such as roadmap and read.

Who holds which role is one more map, from each user's name to the names of the roles they hold. Maya maps to staff. It's a map and not a class, because it only answers one lookup.

You could skip roles and give each person their own grants. It runs. But every staff member then carries a copy of roadmap read, and the next person hired has none until someone remembers.

A check says yes only when a role the user holds has that exact grant. Everything else is no.

{{figure: first-check}}

{{fig:first-check}} runs four checks. Maya reads the roadmap: true. Maya edits the roadmap, or reads the budget: false, since nothing says yes.

The last one is a typo, mayaa. She holds no role, so the answer is false. Had we started from yes, unless something says no, the typo would read the roadmap. A mistake should end in no.

This is **default deny**: the answer is no unless something says yes. It also means every other case only has to say yes.

{{figure: map@roles}}

It costs little: one small class, and one map. But grants are exact. Zoe, the auditor, must read every file, including ones nobody has made yet, and a list of exact grants can't say "any".

## Step 2: Let one grant cover many files {#star}

Zoe holds auditor, and must read the budget, the roadmap, Maya's notes and every file made next month. A grant for each file is a list that's out of date the day a file is made.

> Think first: Zoe must read every file, even ones made next month. How does one grant say that, and who decides whether it covers a check?

| Option | Verdict |
|---|---|
| A grant for every file | Works at a cost: right today, and the file made tomorrow is missed until someone adds a grant |
| A flag on the role, "reads everything" | Works at a cost: one flag for each kind of "all", and the check grows a branch for each |
| A `*` in a grant, matched by the grant itself | Our pick |

So let a grant say "any" with a star: auditor gets `*` read. A star like this is a **wildcard**: a mark that stands for any value.

A grant now does more than hold two names. It answers a question: does it cover this check? So it becomes a small class, Permission, with a file, an action and one method, matches. Each part matches when it is `*`, or equal to the check's part.

{{code: Permission.matches}}

A star means "any" only in a grant. A check names one file, so a `*` in a check is just a name.

{{figure: star}}

{{fig:star}} takes four checks part by part. Zoe reads the budget: true, through `*` read. Zoe edits the budget: false, since read isn't edit.

Then Maya asks to read `*`, meaning every file. Her only grant is roadmap read, and roadmap isn't `*`, so the answer is false. Zoe asks the same and gets true, because her grant has a star there.

Get this the wrong way round, and let a star in a check match any grant, and Maya's one grant would read every file.

{{figure: map@star}}

The cost: a star grant is one grant. It can only be taken away whole, never one file at a time.

So far anyone can call grant and assign with any name. A typo, staf, gives Maya a role that doesn't exist.

## Step 3: Give the roles an owner {#one-owner}

Someone assigns Maya to staf. The map takes it: Maya now holds a role that doesn't exist, and grants nothing. Another call lets a role nobody has made edit the budget, and no code notices either.

> Think first: Someone assigns Maya to staf, a role that doesn't exist. Who should notice, and what comes back?

No code can notice, since no class knows every role. So add the class that does: RoleGraph. It keeps the roles by name, and which user holds which. Every call that changes them comes to it first.

{{figure: refused}}

It checks three things: the role exists, no name is empty, and the call isn't a repeat. If a check fails, nothing changes and the call returns false. Nothing throws, as we were told.

{{fig:refused}} sends four bad calls in. Assigning Maya to staf is false, and so is granting anything to staf. Assigning Maya to staff a second time is false, since she holds it. A role with an empty name is false.

{{code: RoleGraph.assign}}

Users need no set-up. A name becomes a user the first time it's assigned a role, which is why assign makes an empty set for a name it hasn't seen.

The graph answers one question for a check, allows: does any role this user holds have a grant that matches? It asks each role for its grants with permissionsOf. For now that gives the role's own. Step 4 makes it reach further, and step 10 saves what it finds.

{{code: RoleGraph.allows}}

Callers never see RoleGraph. They use AccessControl, a **facade**: one thin class in front that passes each call to the classes behind it. Callers keep one small front while those classes change.

You could keep the maps in AccessControl itself. It runs. But then the class the tests call holds the data and every rule about it, and each new requirement lands there.

{{figure: map@one-owner}}

The cost: every call passes through one more class, and the front holds no logic of its own.

Leo is a lead. Leads edit the budget, and also do everything staff do. Granting lead every staff grant again makes two lists that must be kept the same by hand.

## Step 4: Let a role inherit from its parent {#parents}

Copy staff's grants into lead, and it works today. Next week staff is given the handbook to read. Maya can read it, and Leo, who does everything staff do, can't.

> Think first: Leads do everything staff do, and more. Should lead copy staff's grants, or point at staff? What happens when staff gets a new grant?

| Option | Verdict |
|---|---|
| Copy the parent's grants into the child when they're linked | Breaks: the copy is taken once, so a later grant never arrives, and removing the link can't tell copied grants from lead's own |
| Keep the parent's name, and walk up at check time | Our pick |

{{figure: copies}}

{{fig:copies}} shows both after staff gets the handbook. The copy lacks the handbook. The name finds it.

So a role holds the names of its parents, and add_parent(lead, staff) adds one. Linking roles this way makes a **role hierarchy**: roles linked to parents, so a role gets everything its parents have.

{{code: Role}}

A check walks up from each role the user holds, and joins what it finds. Grants travel up the link only, from parent to child. Staff gets nothing from lead, or Maya could edit the budget.

{{figure: walk-up}}

{{fig:walk-up}} follows Leo. Before the link, he can't read the roadmap. With it, the walk starts at lead and picks up budget edit, then goes up to staff and picks up roadmap read. Roadmap read is among them, so the check is true.

Nothing was copied, so a change at a parent reaches every child on the very next check. Staff is granted handbook read, and Leo reads the handbook: true. Maya still can't edit the budget.

{{figure: map@parents}}

The cost: every check now walks up the parents of every role the user holds.

And someone may link staff under lead. Lead already inherits from staff, so a walk up from lead would go lead, staff, lead, staff, and never end.

## Step 5: Walk each role once, and refuse a loop {#loops}

Someone calls add_parent(staff, lead). Let the link in, and staff inherits from lead: Maya can now edit the budget. And a plain walk up from lead never ends.

> Think first: Someone links staff under lead, but lead is already under staff. What should happen, and when do you find out?

A chain of links that comes back to where it started is a **cycle**. We need two small rules to keep cycles from hurting us.

First, a walk keeps a set of the roles it has seen, and skips them. A role reached by two paths is then visited once. The walk keeps the roles still to visit on a stack, a list we add to and take from at the same end.

{{code: RoleGraph.reach}}

The walk also skips a name that's no longer a role. Step 9 will need that.

Second, a link that would close a loop is refused when it's made. Before linking a role under a parent, walk up from the parent. If the walk reaches the role, the parent already inherits from it, so return false and change nothing.

{{figure: loop}}

{{fig:loop}} tries both. Let the link in, and even with the seen set the walk ends but the meaning is wrong: staff now inherits from lead. Refuse it instead: the walk up from lead finds staff, so add_parent(staff, lead) is false.

{{code: RoleGraph.addParent}}

A repeat is refused too: add_parent(lead, staff) a second time is false, and so is add_parent(lead, lead). Refused at the door, the graph never holds a loop, so every later walk ends. A role may still have several parents.

effective_roles joins the walks of every role a user holds, and lists each role once, sorted. Leo's are lead and staff. Maya's are staff. A name nobody has used gets an empty list.

{{code: RoleGraph.effectiveRoles}}

{{figure: map@loops}}

The cost: each new link costs one walk up. Links are rare and checks are many, so we pay there.

Now Maya wrote the meeting notes. She should edit her own notes, and nobody else's. No grant can say "your own": a grant belongs to a role, not to the person asking.

## Step 6: Add a rule that looks at the owner {#owner-rule}

Maya should edit her own notes, and nobody else's. Grant staff notes edit, and every staff member edits them. Make a role just for Maya's notes, and every new file needs a role of its own.

> Think first: Maya should edit her own notes, and nobody else's. Why can't a grant say that, and what can?

The answer depends on a detail known only when the check is made: who owns this file. So we add a second thing that can answer, a rule.

{{figure: own}}

A Rule has an id, an effect, the file and action it covers, and a condition. The effect is allow or deny. The file and the action may be `*`, as in a grant. Our first rule, own, allows an edit of any file when the person asking owns it.

A rule may deny too, and the next rule will. For now our only rule allows, and step 8 settles what happens when two disagree.

The rules live in RuleSet, keyed by id: each rule is found by its id. Owners are recorded with set_owner(notes, maya). They belong to neither a role nor a rule, so a new part keeps them.

That part is Decider. It holds the owners. A check now goes from AccessControl to Decider, which asks the rules and RoleGraph, and answers. The rule's own code waits for step 7, where a second kind of rule shows how to split it.

{{code: Decider.setOwner}}

Rules may look at the time, so a check now takes one: the new call check_at(user, file, action, at), in whole minutes. A plain check is the same call at 0: midnight, which the coming backup covers. Deciding from details of the request like this is **attribute-based access control**: rules that decide from the request's details, such as who owns the file or the time.

At 10:00, Maya edits her notes: allowed, by the rule own. Leo edits Maya's notes: denied, since nothing says yes. Maya edits the roadmap, which has no owner: denied.

You could store the owner on the role graph, and check it there. It runs. But roles would then know about files and owners, and next about the time, and the graph would stop being only about roles.

{{figure: map@owner-rule}}

The cost: every check now reads every rule. The company has few rules, so reading them all is fine.

Finance wants no edits at all during the nightly backup, from 22:00 to 06:00. That's a second kind of rule, and it denies.

## Step 7: Add a second kind of rule {#hours-rule}

The backup rule denies every edit from 22:00 to 06:00. Put it in Rule as "if the kind is owner, else if the kind is hours", and every new kind opens Rule again.

> Think first: A second kind of rule arrives, one that looks at the time. Where does its code go, so that a third kind changes nothing else?

| Option | Verdict |
|---|---|
| An if for each kind inside Rule | Works at a cost: each new kind opens Rule, and what each kind reads is mixed into one method |
| A subclass of Rule for each kind | Works at a cost: a rule's kind is fixed by its class, and each kind repeats the same constructor for its effect and its file and action |
| A Condition behind one method, handed to the rule | Our pick |

{{figure: kinds}}

So give each kind its own small class behind one method, holds. Condition is an interface: a type that names the methods a class must have, and says nothing of how they work. OwnerOnly and DuringHours both have holds, so Rule only asks its condition, and never learns its kind. Python needs no such type: any object with a holds method will do.

Each kind reads different details. So every condition gets the same one object, a Request: the user, the file, the action, the time and the owner. The Decider builds it once for each check.

{{code: Request}}

{{code: OwnerOnly}}

DuringHours takes the minute of the day: the time in minutes, divided by 1,440, the minutes in a day, with the remainder kept. It holds from the start up to, but not including, the end.

When the start is above the end, the window runs past midnight. Then it holds when the minute is at least the start, or below the end.

Compare the minute with both ends at once, and the night never holds. 23:00 is after the start, but not before 06:00.

{{code: DuringHours.holds}}

{{figure: clock}}

{{fig:clock}} tests the night rule, which runs from minute 1,320 to minute 360. Eleven at night is inside, and ten in the morning outside.

The ends are where code goes wrong. 06:00 is outside, since the end isn't included. 22:00 is inside, since the start is.

Time 2,820 is 23:00 on the next day, so it's inside too. A plain check is at midnight, and that's inside.

Equal ends never hold. A rule for the whole day runs from 0 to 1,440.

Rule now has one method. Its file and action match as a grant's do, and then it asks its condition.

{{code: Rule.applies}}

RuleSet.add is the one place that turns a kind's name into a condition. It also refuses what can't be a rule: an empty or repeated id, a bad effect, an unknown kind, or hours outside a day.

{{code: RuleSet.add}}

This shape is the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another. 
{{figure: map@hours-rule}}

The cost: a Request is built on every check, whether a rule reads it or not. And a new kind still needs one more name in RuleSet.add.

Now Maya edits her notes at 23:00. The rule own says allow, the rule night says deny, and nothing yet says which wins.

## Step 8: Settle a conflict the same way every time {#conflicts}

Maya edits her notes at 23:00. Two rules apply: own allows, and night denies. Take the first rule that applies, and the answer depends on which was added first.

> Think first: Maya edits her own notes at 23:00. One rule allows, one denies. What is the answer, and does it change if the rules were added the other way round?

{{figure: adding-order}}

{{fig:adding-order}} runs the same request twice. Own then night lets her edit. Night then own stops her. One request has two answers.

| Option | Verdict |
|---|---|
| The first rule that applies wins | Breaks: the answer depends on the order the rules were added in |
| Allow wins, since someone said yes | Breaks: Leo's grant lets him edit the budget during the backup, and a ban any grant can undo bans nothing |
| Deny rules, then grants, then allow rules, then deny | Our pick |

"The more specific rule wins" sounds fair, but it doesn't settle this. Own and night both cover any file's edit, so neither is more specific, and the tie is still open.

So write one order, once, in Decider.decide.

1. If any rule that applies denies, the answer is deny.
2. Otherwise, if a role the user holds grants it, allow.
3. Otherwise, if any rule that applies allows, allow.
4. Otherwise, deny.

{{figure: order}}

This is **deny overrides**: when rules disagree, any deny that applies wins. A deny rule beats every grant, star grants too.

RuleSet lists the rules that apply in order of id, sorted as text, so rule10 comes before rule2. When several could be named, the smallest id is.

{{code: RuleSet.applicable}}

The same method makes the reason: "deny rule night", "allow permission", "allow rule own" or "deny default". An empty name or a negative time is "deny default", before anything is read.

{{code: Decider.decide}}

AccessControl.why returns that reason. check_at returns true exactly when the reason starts with allow, so the answer and its reason can't disagree. Work them out in two methods, and they agree today, but the next change to the order is made in one and not the other.

{{fig:order}} runs five checks. Maya's notes at 23:00 are "deny rule night", and at 10:00 "allow rule own".

Leo's budget edit at 10:00 is "allow permission", and late at night "deny rule night". Maya's budget edit in the morning is "deny default".

A plain check is at midnight, inside the backup, so check(leo, budget, edit) is now false.

Now add a rule after night: add_rule(freeze, deny, hours, budget, edit, 0, 1440) denies budget edits all day. Leo's edit at 23:00 is now "deny rule freeze": both deny, and freeze sorts first. The order they were added in never matters.

Grants come before allow rules only to choose the reason. Either order allows.

{{figure: map@conflicts}}

The cost: every check reads every rule, even when a role has already said yes, because a deny rule may still apply. With thousands of rules, keep them in a map by file and action, and read only those that could match.

Everything so far only adds. Then lead loses the right to edit the budget, and a role is deleted. What does the next check see?

## Step 9: Take grants, links and roles away {#taking-away}

The company changes. Lead loses budget edit, Maya leaves the staff team, a link is undone, and the staff role is deleted and made again. Each change must count on the very next check.

> Think first: Staff is deleted. What happens to Maya, to Leo, who reached the roadmap only through staff, and to a new role named staff?

A role holds its parents' names, and every check reads grants as they are now. So taking something away is removing it from one set.

revoke removes one exact grant. It can't undo part of a star grant: revoke(auditor, budget, read) is false, since auditor has no such grant, and Zoe still reads the budget through `*` read.

{{code: RoleGraph.revoke}}

unassign takes one role from one user, and returns false if they didn't hold it. remove_parent removes one link. After that, the link can be made again, either way round.

{{code: RoleGraph.unassign}}

remove_role deletes the role, its grants, every assignment of it and every link to it. A role made again with the same name starts empty, and nobody holds it.

{{code: RoleGraph.removeRole}}

Each of these counts on the next check. Start each from the company as step 8 left it, with remove_rule(freeze) called, and check at 10:00.

- Revoke lead's budget edit, and Leo's edit becomes "deny default".
- Take staff from Maya with unassign, and she can't read the roadmap.
- Remove lead's link to staff, and Leo can't read it either.

{{figure: remove-staff}}

{{fig:remove-staff}} deletes staff. Maya's effective roles are an empty list, and Leo's are only lead. Leo can't read the roadmap, but at 10:00 still edits the budget. Then add_role(staff) is true, and Maya still can't read the roadmap.

Keeping a deleted role's assignments, in case it's made again, sounds kind. But Maya would then get whatever the new staff is granted, though nobody gave it to her.

{{figure: map@taking-away}}

The cost: to drop the links and assignments, remove_role looks at every role and every user. Deletes are rare.

Every check still walks the roles again from the start. Checks must stay fast while roles change, and never answer from old data.

## Step 10: Save what each role reaches {#saved-sets}

Roles change while the system is in use. Checks must stay fast, and must never answer from old data.

> Think first: Checks must be fast, and roles change while they run. What do you keep between checks, and when do you throw it away?

Walk once, and keep the result. The first time a role is needed, the graph walks up from it, joins every grant it reaches, and saves that set under the role's name. Later checks read the saved set. That's a cache: a copy kept so it needn't be worked out again. A check still scans the set with matches, which stays short for one role.

{{code: RoleGraph.permissionsOf}}

| Option | Verdict |
|---|---|
| Save nothing, and walk on every check | Works at a cost: always right, but every check pays for the whole walk, however rarely roles change |
| Save each user's answer to each check | Breaks: the answer also depends on rules and the time, and at 22:00 the same check changes with no change to roles |
| Save each role's set, and clear only that role's set on a change | Breaks: staff gets the handbook, staff's set is cleared, and lead's saved set still lacks it |
| Save each role's set, and clear every set on any change to roles | Our pick |

Any change to grants, links or roles clears every saved set: grant, revoke, add_parent, remove_parent and remove_role.

{{code: RoleGraph.grant}}

Why every set? A change to staff reaches lead's set too. A role knows its parents but not its children, so finding who is affected needs a walk down that nobody keeps.

{{figure: saved}}

{{fig:saved}} starts with two saved sets. Leo has checked, so lead's set holds budget edit and roadmap read. Maya has checked, so staff's set holds roadmap read. Then staff is granted handbook read.

Clear only staff's set, and lead's old set stays: Leo gets false for the handbook, while Maya gets true. Clear every set, and Leo's next check walks lead again and gets true.

Throwing a saved answer away when what it was worked out from changes is **cache invalidation**.

Assign and unassign clear nothing, because the sets belong to roles, not to users. Give Maya lead, and lead's set stays where it is. She can edit the budget at once. Clearing there too would be right, but wasted.

{{figure: twist-roles-change}}

{{fig:twist-roles-change}} is what to say when you're asked what changed. RoleGraph gets one field and clears it in five methods. Nothing else changes: the Decider still asks allows, and the rules never see the sets.

{{figure: map@saved-sets}}

The cost: one change makes the next check of every role walk again. Changes are rare and checks are many, so that's cheap.

Nothing the tests call is left open. But a check and a change at the same moment can still save a set that's already old. Go deeper shows how, and the one lock that stops it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. Callers talk to AccessControl, which passes every call along. The Decider holds the owners and settles each check in one order.

RoleGraph owns the roles, who holds them, and a saved set for each role. RuleSet keeps the rules, and each Rule asks one Condition whether it holds.

Here's one check through all of it.

{{figure: read-roadmap}}

And a change followed by a check, which shows the saved sets at work.

{{figure: grant-then-check}}

Each class has its own reason to change. A new kind of rule is a new Condition and one name in RuleSet.add. A new way to settle a conflict opens Decider.decide and nothing else. A change to how roles link opens RoleGraph.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: names, the star, which way grants travel, what's left out |
| 10 | Steps 1 to 3: roles and grants, the star, the graph |
| 8 | Steps 4 and 5: parents, and the loop |
| 12 | Steps 6 to 8: two kinds of rule, and the order |
| 6 | Steps 9 and 10: taking away, and the saved sets |
| 4 | A push or two |

Say early why there's no User class. Write Decider.decide and the hours condition in full, since those are the two methods people get wrong. The rest can be a name and a line of talk.

If time runs short, speak the saved sets instead of writing them: one map, cleared on every change. But keep the order of settling, which is worth more than another class.

Then expect a push or two. The usual ones are a rule about a department, folders, a role that ends, a record of every decision, and two callers at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one class and one map, and let each request in the company break it.

1. Maya and the roadmap: a Role with grants, and no by default.
2. Zoe and every file: a star, matched by the grant.
3. A typo in a role's name: a graph that checks every call.
4. Leo and the handbook: a parent's name, walked at check time.
5. Staff under lead: a walk that sees each role once, and a loop refused.
6. Maya's own notes: a rule, and a Decider to hold the owners.
7. The nightly backup: a Condition behind one method.
8. Two rules that disagree: deny, then grants, then allow, then deny.
9. Changes: one set each, and the next check is right.
10. Fast checks: a saved set for each role, all cleared on any change.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A rule about the caller's department {#department-rule}

"A new kind of rule is needed, one that looks at the caller's department. How do you add it?"

{{figure: twist-new-rule-type}}

The rule itself is one new class, SameDepartment, with a holds method like the others. RuleSet.add learns one more kind's name. add_rule has no place for a department's name today, so it takes one more argument.

But the fact has to reach the request. Nothing records departments yet, so the Decider keeps them beside the owners, and AccessControl gets one more call to set them. Request gets a department field, which the Decider fills.

Rule, Condition, the order in Decider.decide, RoleGraph and its saved sets stay as they are. So it isn't one class. Say that, and say why: a new kind of rule can need a new fact, and the fact needs a home.

### Folders that hold files {#folders}

"Resources are now folders, and a grant on a folder covers everything inside it. What changes?"

{{figure: twist-resource-tree}}

Permission.matches asks a new question: is the grant's file the check's file, or a folder above it? With paths such as `/finance/budget`, that's a test of whether one path starts the other, at a slash.

Rule.applies repeats the `*` test today, so it changes too. Better: let a rule keep a Permission as its pattern, and the change is made once.

Roles, parents, the saved sets and the order stay the same. revoke stays exact. Ask whether the owner of a folder also owns the files in it, since the rule own reads the owner of the file named.

### A role held until a given time {#until}

"A user should hold a role only until a given time. Where does that go?"

{{figure: twist-timed-assignment}}

An assignment now holds an end time, so the map of who holds what keeps a role and its end. assign takes the end. RoleGraph.allows and effective_roles take the time, which the Decider passes down.

The saved sets stay valid, since they belong to roles, not to users. The rules and the order stay too.

A plain check is at time 0, before any end, so it sees every timed role as held. Say whether that's what they want, or whether check should take the time as well.

### A record of every decision {#decision-log}

"Every decision must be recorded with what decided it. How would you add that?"

{{figure: twist-audit-trail}}

One place decides, so recording is one step at the end of Decider.decide: the user, the file, the action, the time and the reason. Nothing else changes.

There's a catch. check and why both call decide, so a why after a check is recorded twice. Record only checks, or mark each record with the call that made it.

The record grows without end. Keep only the newest records up to a fixed count, or send them to a store outside memory.

### A check and a change at once {#two-at-once}

The tests call one method at a time. A real server doesn't: two callers can run at the same time, each using our classes without waiting for the other.

Here's what goes wrong. Leo's check starts its walk, lead then staff. While it walks, a grant gives staff the handbook, and clears every set. Then the check saves the set it worked out, which lacks the handbook.

{{figure: race}}

{{fig:race}} shows the result. Leo can't read the handbook until the next change, while Maya can. Nothing throws, and nothing says the answer is old.

So let one caller in at a time, with a lock: something only one thread can hold, while the others wait for it. Put one lock on AccessControl, and take it once in each public method.

```java
public synchronized boolean check(String user, String resource, String action) {
    return allowed(decider.decide(user, resource, action, 0));
}

public synchronized boolean grant(String role, String resource, String action) {
    return roles.grant(role, resource, action);
}
```

```python
def check(self, user, resource, action):
    with self.lock:  # threading.Lock(), made in __init__
        return self._allowed(self.decider.decide(user, resource, action, 0))

def grant(self, role, resource, action):
    with self.lock:
        return self.roles.grant(role, resource, action)
```

No public method calls another, and decide and the graph below it take no lock. So nothing waits for a lock it already holds. Every read and write of the saved sets happens inside it.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment again. The grant waits until the check is done, then clears the set the check saved.

The price is that checks wait for each other too. A read-write lock lets checks run together and makes changes wait alone, such as Java's ReentrantReadWriteLock. But checks aren't only reads here: they write the saved sets. Two checks at once then need a map that's safe to write from two threads, such as a ConcurrentHashMap.

The whole code at the end of the steps is what the tests run, and it leaves the lock out on purpose.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Give each job one file, named after it. The reviewer opens the file tree first.

- The class the callers use: `solution.py`, or `AccessControl.java`.
- Roles, who holds them and the saved sets: `roles.py`, or `RoleGraph.java` and `Role.java`.
- Grants and the request: `models.py`, or `Permission.java` and `Request.java`.
- The rules and their kinds: `rules.py`, or `RuleSet.java`, `Rule.java`, `Condition.java`, `OwnerOnly.java` and `DuringHours.java`.
- The order of settling: `decider.py`, or `Decider.java`.

{{timeplan}}

Get grants and default deny right before anything clever. Parents come next, then the rules and the order, and the changes last. Keep time for a demo and one live change.

Write a small demo that runs the company: Maya, Leo and Zoe, then the 23:00 edit with why. The reviewer runs that first.

Then expect these.

- "Where would I add a new kind of rule?" Open RuleSet.add and a Condition, from step 7.
- "Why is there no User class?" Ask what it would do, as step 1 does.
- "Why does deny win?" Show Leo's budget edit during the backup, from step 8.
- "What if roles change while checks run?" Show the saved sets, from step 10.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Roles and permissions** is steps 1 to 3. A check reads the grants of each role a user holds. These tests catch people:

- a `*` in a check, which matches only a star grant
- a repeat grant or assignment, and an empty name
- unassign of a role not held

**Role hierarchy** is steps 4 and 5. A check walks up the parents. These tests catch people:

- a link that would close a loop, and a repeat link
- a role reached by two paths, listed once
- effective roles of a name nobody has used

**Rules and conflicts** is steps 6 to 8. A check reads every rule. These tests catch people:

- the end of a window, which isn't included, and a window past midnight
- a plain check at midnight, inside the backup
- two rules that deny, where the smallest id is named

**Changing roles** is steps 9 and 10. These tests catch people:

- revoking part of a star grant
- a role deleted and made again, which nobody holds
- a saved set read after a change
