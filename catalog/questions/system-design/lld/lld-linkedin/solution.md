## The question {#question}

Three people at a small design studio use a professional networking site: Maya, Theo and Iris. They ask each other to connect, list their skills, endorse each other's, and choose who may look at their profiles. Design the classes behind it.

{{figure: three-members}}

{{fig:three-members}} shows the three at the end of the story. Look at Maya's row: she is connected to Theo only, and only her connections may look at her profile.

One problem to keep in mind. Maya sends Theo a request to connect, so Theo is the one asked. Then Maya, not Theo, calls accept, the call that says yes to a request. The question is whether that makes them connected.

Later, once Theo has said yes, Maya lets only her connections look at her profile, and Theo disconnects. The question is whether he may still look at it. Steps 3 and 9 answer both.

Your code is checked by a fixed set of tests. They call one class, Network, one call at a time, and compare each answer. The tests also use a name that never joined, zed, to check what a call from a stranger does.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a member? Do they have passwords, photos or a feed? | Only a non-empty name, and capitals matter, so maya and Maya are two members. Members are never removed. Logins, photos, messages, feeds and notifications are out of scope. |
| Who may send a request to whom? | Any member to any other, while they are not connected and no request waits between them, whichever way it was sent. A sender can't take a request back. |
| Who answers a request, and what happens to it then? | Only the member it was sent to. accept connects the two; decline doesn't. Either way the request is gone, and a declined pair may ask again. Waiting requests are listed oldest first. |
| Is a connection one way, and can it end? | Both ways, always. connections lists names in plain character order, capitals first. Either member may disconnect, which ends it for both, and they may connect again. |
| What is a skill, and who may endorse one? | A non-empty name, once per member, listed in the order added. A connected member other than the owner may endorse a skill on the profile, once. Removing a skill removes its endorsements; endorsements stay when two members disconnect. |
| What privacy choices are there? | `public`, `connections` or `private`, in lower case; new members are `public`. The owner may always look. A level changes only can_view and visible_skills, and the `connections` level follows the connection as it changes. |
| What does a call that can't be carried out do? | Nothing throws. It returns false, 0 or an empty list, and changes nothing. |
| How big does it get, and is it one thread? | A few thousand members, a few hundred connections each at most. Everything is in memory. It is one thread, one call at a time: the tests call one method, wait for its answer, then call the next. |

These are the calls the tests make, written the Python way; Java spells them sendRequest and so on. Each is built in the step that needs it.

| Call | Takes, in this order | Returns; when refused |
|---|---|---|
| join | a name | true; false |
| send_request | the sender, the receiver | true; false |
| pending | a member | the senders waiting, oldest first |
| accept, decline | the member answering, the sender | true; false |
| are_connected, disconnect | two members | true; false |
| connections | a member | names, capitals first |
| add_skill, remove_skill | a member, a skill | true; false |
| skills | a member | skills in the order added |
| endorse | the endorser, the member, the skill | true; false |
| endorsement_count, endorsers | a member, a skill | a count, or names; 0 or empty |
| set_visibility | a member, a level | true; false |
| can_view, visible_skills | the viewer, the member | true, or skills; false or empty |

The reference is our working solution, which we ran to get every value. A side run is an extra run of it, often with one method changed, and we say what changed. Code is shown in Python and Java.

The tests make one call at a time, in memory. So the reference never makes one caller wait for another, keeps nothing on disk, and reads no clock. Every claim below that two things agree holds one call at a time.

Names are sorted in plain character order: "Zed" sorts before "alice", because capitals come first.

The statement asks which classes and interfaces we would create. There is one interface, a list of methods a class promises to have: Visibility, in Java only; step 8 says what stands in for it in Python. To look at a profile means can_view answers true.

The statement also says a connection must be "visible" to both members or neither. We take that to mean are_connected and connections agree from both sides.

Done well, a refused call never throws and changes nothing, and lists come in a stated order.

Not now: following, blocking, requests that lapse, and connections in common. Two threads, lines of work running at once in one program, are out too. So is saving to disk: a restart loses every member. Go deeper says where each goes.

## Step 1: Keep each member under their name {#members}

Maya, Theo and Iris join. Every later call names members, so each name must find its member. A second maya, or an empty name, must change nothing. Two classes do this: Network, which the tests call, and Community, which keeps the members.

> Know first: A class, such as Member, has its own data, its fields, and its own actions, its methods. A map is a lookup from a key to a value: here, from a name to the member with it.

> Think first: Maya joins twice, and someone joins with an empty name. What does each join answer, and which class decides?

Community keeps a map from each name to its Member, and a Member holds only a name for now. The join method checks first. An empty name, or one the map already holds, answers false and adds nothing. Capitals matter, so join Maya would make a second member.

{{code: Community.join}}

The tests call one class, Network. It keeps nothing and decides nothing: each of its methods passes the call to Community as it came.

{{code: Network.join}}

That's the **Facade pattern**: one small class in front that passes calls on, and stays put while the classes behind it change.

Each table of options, like this one, judges one option a row: it works at a cost, or it breaks. Our pick is the one we build.

| Option | Verdict |
|---|---|
| Network keeps the maps and makes every check itself | Works at a cost: it passes this step, but every later rule lands in the class the tests call, beside every other method |
| A list of names, searched on every call | Works at a cost: a scan, a look at every name in turn, on each call, and nowhere to hang a profile later |
| A map from name to Member, kept by Community behind a thin Network, one with no logic of its own | Our pick |

So far: nothing. join(maya), join(theo) and join(iris) answer true each. Then join(maya) again answers false, and so does join with the empty name.

{{figure: member-lookup}}

{{fig:member-lookup}} follows the second join of maya. Look at messages 3 and 4: Community finds maya in its map, so nothing is added.

This picture is a class diagram: a box per class, a line where one class holds another. It grows with each step.

{{figure: map@members}}

The cost: one more class to pass through on every call. Next, Maya wants to connect with Theo, and her request needs somewhere to wait until he answers.

## Step 2: Let a request wait in the receiver's list {#requests}

Maya asks Theo to connect, then Iris does. We write "maya to theo" for send_request(maya, theo), and use it for sends only: Maya sends, Theo receives. Theo must see both requests, Maya's first, and while hers waits, theo to maya would make two requests for one pair.

> Think first: Maya's request to Theo waits. What do theo to maya and maya to theo answer now, and why?

A new class, Relationships, keeps who waits for whom. It holds a map from each receiver to a list of the senders waiting on them. A list keeps its items in the order they were added, so the oldest comes first. Theo's list means the senders waiting on Theo.

{{code: Relationships.request}}

pending(theo) returns a copy of Theo's list, so a caller can't change it, or an empty list for anyone with none.

{{code: Relationships.pendingFor}}

send_request starts with four checks. Each is a **guard clause**: a check at the top of a method that answers false before anything changes. (1) Both are members, (2) they differ, (3) they are not connected, and (4) no request waits between them either way.

Only then does the sender go to the end of the receiver's list.

{{code: Community.sendRequest}}

No pair is connected yet, so the connected check never refuses here; step 4 gives it something to read. The either-way check looks in both lists.

{{code: Relationships.isWaiting}}

| Option | Verdict |
|---|---|
| File each request under its sender | Works at a cost: pending(theo) must then search every member's list for theo |
| A set of senders for each receiver, a collection with no repeats | Breaks: a plain set keeps no order, and pending must list the oldest first |
| Refuse only the same request again | Breaks: in a side run, theo to maya answered true while hers waited. Later, when Theo said yes, Maya's list still held theo, a request between two connected members |
| A list of senders for each receiver, in arrival order | Our pick |

So far: three members, nothing waiting. The sends maya to theo and iris to theo answer true, and pending(theo) is maya, iris. The send theo to maya answers false, since a request already waits the other way. So does maya to theo again.

The sends maya to maya, maya to zed and zed to maya answer false each. Both pending(maya) and pending(zed) are empty.

{{figure: theo-waiting}}

{{fig:theo-waiting}} shows Theo's list after each send. Look at the last strip: theo to maya finds maya already waiting in Theo's list.

The diagram adds Relationships.

{{figure: map@requests}}

The cost: each send scans two waiting lists, up to a few thousand names, still a quick scan at this size. A request is only a name in a list, with no id and no time.

Next, Theo's list holds maya and iris, and someone must answer them. Maya sent one, and she is a member too.

## Step 3: Let only the receiver answer {#answer}

Maya's request waits in Theo's list. Maya calls accept(maya, theo), saying yes for him. If that connected them, any member could connect herself to anyone she had asked.

> Think first: Maya sent Theo a request. What do accept(maya, theo) and accept(theo, maya) each answer, and what makes the first fail?

In accept(member, sender) and decline(member, sender), the first name is the one answering. There is no log-in here, so the name passed is trusted; logins are out of scope. Both calls look only in the answering member's own list.

Relationships.take(receiver, sender) removes the sender from the receiver's list, and says whether it was there.

{{code: Relationships.take}}

Maya's list holds nothing from Theo, so accept(maya, theo) finds nothing and answers false. No line asks who is answering. The request is filed under its receiver, so only the receiver can reach it, and an answered request is gone.

decline is a take and nothing more, so the pair may ask again. For now accept also only takes the request out; step 4 adds the connect.

{{code: Community.decline}}

| Option | Verdict |
|---|---|
| Look for the request in either member's list | Breaks: in a side run, accept(maya, theo) answered true. Maya said yes to her own request |
| A Request object with a status: waiting, accepted or declined | Works at a cost: answered requests pile up, and every "does one wait?" check must skip them. The tests never ask about an answered one |
| Take the request out of the receiver's own list | Our pick |

So far: Theo's list is maya, iris. Maya's accept(maya, theo) and decline(maya, theo) answer false, and Theo's list is unchanged. Theo's decline(theo, iris) answers true and leaves maya. A second time, it answers false.

Theo's accept(theo, maya) answers true and empties the list, and a second time answers false. Then iris to theo answers true again, and Theo's list is iris.

{{figure: who-answers}}

{{fig:who-answers}} puts the two lists side by side. The middle strip is the side run that looks in both. Look at Maya's list in the last strip: accept(maya, theo) looks only there, and finds nothing.

In the diagram, Relationships now takes requests out too.

{{figure: map@answer}}

The cost: take scans that same waiting list, up to a few thousand names. A sender can't withdraw a request; nobody asked for that. Next, Theo said yes to Maya. Both must now see the connection, from either side, or neither must.

## Step 4: Write a connection for both members at once {#both-sides}

Theo accepts Maya. are_connected(maya, theo) and are_connected(theo, maya) must agree, and so must their lists. Written on one side only, Theo lists Maya, Maya lists nobody, and Maya may send Theo a fresh request.

> Think first: Theo accepts Maya's request. Which two sets change, and which class is the only one that writes them?

Relationships keeps a second map, from each member to the set of names they're connected to. A set holds each name once, in no order. The connect method adds each name to the other's set. The disconnect method takes both out. Nothing else writes the map.

{{code: Relationships.connect}}

{{code: Relationships.disconnect}}

So one fact always holds: Theo is in Maya's set exactly when Maya is in Theo's. That's an **invariant**: a fact about the data that holds before and after every call. It holds one call at a time; Go deeper shows what a second caller could see.

accept is now a take, then a connect.

{{code: Community.accept}}

Relationships.connected looks in one set, and are_connected calls it. The connections call sorts the set in plain character order. The connected check in send_request now has something to read.

{{code: Relationships.friendsOf}}

| Option | Verdict |
|---|---|
| Write only the accepter's side | Breaks: in a side run, Theo listed maya and Maya nobody; are_connected(maya, theo) was false, and maya to theo answered true |
| Write one side, and check both on every read | Works at a cost: are_connected looks twice, and listing Maya's connections searches every other member's set |
| Each Member keeps its own set, and accept writes both | Works at a cost: two objects kept in step by every caller that connects or disconnects, not by one class |
| One map in Relationships, written for both names by connect and disconnect only | Our pick |

So far: Theo accepted Maya, and Iris's request waits. The call are_connected answers true both ways. Maya's connections are theo, and Theo's are maya.

A send either way between them answers false. Theo's accept(theo, iris) answers true, and Theo lists iris, maya.

Both are_connected(maya, iris) and are_connected(maya, maya) are false. Then disconnect(iris, theo) answers true: Theo lists maya, and Iris nobody. Again, it answers false. After theo to iris and accept(iris, theo), Theo lists iris, maya once more.

{{figure: two-sides}}

{{fig:two-sides}} shows the connections lookup just after Theo's yes, written two ways. Look at Maya's set in the first strip: empty, though Theo's holds maya.

In the diagram, Relationships keeps connections too. That finishes connections.

{{figure: map@both-sides}}

The cost: each connection is stored twice, once under each name, and only one class keeps the two equal. Next, Maya wants to list her skills, sql and then python.

## Step 5: Give each member a profile of skills {#skills}

Maya lists sql, then python. They must come back in that order, each once. python and Python would be two skills.

> Think first: Maya adds sql, python and sql again. What does each call answer, and what does skills(maya) return?

Each Member is made with its own Profile, and the profile keeps a list of skill names in the order added. add_skill refuses an empty name and one already there.

{{code: Profile.addSkill}}

The member owns its profile: made with it, never shared, never swapped. That's **composition**: an object built from parts it makes and owns. Community finds the member and hands the call over; a stranger gets false.

{{code: Community.addSkill}}

skills returns a copy of the list, or an empty list for a stranger.

{{code: Community.skills}}

| Option | Verdict |
|---|---|
| Put the skill list straight on Member | Works at a cost: Member would hold a name, a list and later more, which change for different reasons |
| One map in Community from member to skills | Works at a cost: the class that checks requests and connections would also keep every profile's data |
| Profile as a subclass of Member | Works at a cost: Theo's profile would be a second member with its own name, one person held as two objects |
| A Profile that each Member makes and owns | Our pick |

So far: Maya and Theo are connected, and Theo and Iris reconnected at the end of step 4. Maya adds sql, then python: true each. Adding sql again, the empty name, or sql for zed answers false.

Now skills(maya) is sql, python, and skills(zed) is empty. Theo adds design and figma, and Iris has none.

{{figure: maya-skills}}

{{fig:maya-skills}} runs Maya's calls on her profile. Look at the rows that answer false: the skills after them don't change.

The diagram adds Profile.

{{figure: map@skills}}

The cost: the repeat check scans the list, a handful of names. Next, Theo wants to endorse Maya's sql, and each endorser must count once.

## Step 6: Keep endorsements apart from the skills {#endorse}

Theo endorses Maya's sql: endorse(theo, maya, sql), the endorser first. Only a connected member other than Maya may, once for each skill, and only for a skill she has. The count and the endorsers must be found from the skill's name.

> Think first: Maya and then Iris endorse Theo's design, and Iris disconnects from Theo. What are the count and the endorsers, and may Iris endorse figma?

Profile gets a second part, Endorsements: a map from each skill to the names who endorsed it. Its add refuses a name already there, so each endorser counts once. Its endorsers sorts the names in plain character order, and endorsement_count is how many there are.

{{code: Endorsements.add}}

{{code: Endorsements.endorsers}}

Community.endorse makes the checks that need the member list. Both are members, they differ, they're connected now, and the skill is on her profile.

{{code: Community.endorse}}

{{code: Profile.hasSkill}}

Two checks look redundant. Nobody is connected to themselves, and a stranger is connected to nobody, so the connected check alone would refuse both a self-endorsement and a stranger as endorser. The owner check stays, since Community needs her profile.

| Option | Verdict |
|---|---|
| A Skill object holding its name and its endorsers | Works at a cost: removing a skill drops its endorsers for free, but skill order and the once-each rule share one class |
| Keep endorsements with the endorser: whom Theo endorsed | Works at a cost: counting Maya's sql means asking every member |
| A number per skill | Breaks: a number can't say who endorsed, so Theo's second try would count twice, and endorsers has nothing to list |
| A map from skill to endorsers, apart from the skill list | Our pick |

The skill list and the endorsements change for different reasons, so each is its own class. That's the **single-responsibility principle**: a class has one reason to change.

So far: Maya has sql and python and Theo design and figma; Maya and Theo are connected, and so are Theo and Iris. theo endorses maya's sql: true, and a second time false. Iris, not connected to Maya, is refused, and so is Maya on her own sql. go and SQL, which Maya doesn't have, answer false.

Maya, then Iris, endorse Theo's design: true each. It counts 2, with endorsers iris, maya. Maya's sql counts 1, from theo, and her python has none.

Then Iris disconnects from Theo: disconnect(iris, theo) answers true, and Theo's design still counts 2. Iris's endorsement of his figma answers false.

{{figure: endorsement-book}}

{{fig:endorsement-book}} sets what is kept beside what is read. Look at the last strip: the names come back sorted, though Maya endorsed first.

The diagram adds Endorsements.

{{figure: map@endorse}}

The cost: every "already endorsed?" check scans that skill's names, and endorsers sorts on every call: a few names each. Next, Maya removes sql. Theo's endorsement of it must not wait in the map for sql to come back.

## Step 7: Take a skill away with its endorsements {#remove-skill}

Maya removes sql, which Theo endorsed. If only the name goes, his endorsement stays in the map. When she adds sql again it counts 1 at once, and Theo can't endorse it again.

> Think first: Maya removes sql and adds it again. Where does it sit in her list, what is its count, and may Theo endorse it?

Profile.remove_skill takes the name out of the list and tells Endorsements to clear that skill, in one method. The profile calls clear; it doesn't reach into the endorsements' map. Community.remove_skill finds the member and hands the call over, as add_skill does.

{{code: Profile.removeSkill}}

{{code: Endorsements.clear}}

So a removed skill takes its endorsements with it. One added again starts at 0, and anyone may endorse it. That's a **cascading delete**: removing a thing also removes what hangs off it.

| Option | Verdict |
|---|---|
| Take out the name only | Breaks: in a side run, sql added again counted 1, and Theo's endorse answered false |
| Community calls clear after remove_skill | Works at a cost: every caller that removes a skill must remember the second call |
| Profile takes out the name and clears its endorsements in one method | Our pick |

So far: Theo endorsed Maya's sql. Maya removes sql: true. Her skills are python, and sql has no endorsers. Theo's endorsement of sql answers false, as she has no sql, and removing it again answers false.

She adds sql back: true, and her skills are python, sql, with sql at 0. Now Theo's endorsement of sql answers true, and it counts 1. Removing zed's sql or Maya's go answers false.

{{figure: sql-removed}}

{{fig:sql-removed}} shows sql after it comes back, two ways. Look at the count in each strip: the side run keeps Theo's old endorsement.

In the diagram, Profile now clears a skill's endorsements with it. That finishes endorsements.

{{figure: map@remove-skill}}

The cost: Profile calls one method of Endorsements, clear, when a skill goes, and Community still reaches through Profile to add and count. Next, Maya wants only her connections to look at her profile.

## Step 8: Give each member a rule for who may look {#who-may-look}

Maya chooses who may look at her profile: every member, her connections, or only herself. can_view and visible_skills must follow her choice, and a new choice later must not mean editing can_view. visible_skills(viewer, member) returns the member's skills if can_view is true, else an empty list; step 9 builds it.

> Think first: Maya chooses the `connections` level. Which of Maya, Theo, Iris and zed may look, and what does Iris get from visible_skills?

A level is a word, such as `connections`. Its rule is the small object that decides. Each rule is a class with one method, allows(viewer, owner, relationships): the viewer first, then the owner. Relationships is passed in so a rule can ask who is connected.

Anyone answers true, ConnectionsOnly asks whether the two are connected, and OnlyMe answers false. A Member holds one rule, Anyone at the start.

{{code: Member}}

set_visibility turns `public`, `connections` or `private` into its rule, and refuses any other word.

{{code: Community.setVisibility}}

can_view(viewer, owner) checks both are members, lets the owner in, then asks the owner's rule.

{{code: Community.canView}}

That's the **strategy pattern**: a swappable object that holds one rule. can_view never names a level.

How this looks in each language: in Java the three rules share the interface Visibility, which also turns a word into a rule. Python has a lookup from word to rule.

```java
// An interface: a list of methods a class promises to have.
interface Visibility {
    boolean allows(String viewer, String owner, Relationships relationships);

    static Visibility named(String level) {
        if (level.equals("public")) {
            return new Anyone();
        }
        if (level.equals("connections")) {
            return new ConnectionsOnly();
        }
        if (level.equals("private")) {
            return new OnlyMe();
        }
        return null;
    }
}
```

```python
VISIBILITIES = {"public": Anyone(), "connections": ConnectionsOnly(), "private": OnlyMe()}


def named(level):
    """The rule with this name, or None. No base class: any object with allows will do."""
    return VISIBILITIES.get(level)
```

| Option | Verdict |
|---|---|
| A level word on Member, and a switch in can_view | Works at a cost: every new level edits can_view, and the level rules sit beside the membership checks |
| Two true-or-false flags on Member | Works at a cost: two flags can say three levels, but the fourth combination means nothing and a bug can store it. A rule object can't be half-set |
| One small class per level, held by the member | Our pick |

So far: Maya is connected to Theo, not to Iris, and everyone is `public`. Iris may look at Maya. Then set_visibility(maya, connections) answers true.

Now Theo may look at Maya and Iris may not. Maya may look at herself, and at Iris, who is `public`.

Theo's visible_skills(theo, maya) is python, sql, and Iris's is empty. Maya's set_visibility with friends, Private or the empty word answers false, and Theo may still look. Anything with zed answers false. Setting `connections` again answers true.

{{figure: three-levels}}

{{fig:three-levels}} is a side run that sets each level in turn. Look at Maya's own row: the owner may always look.

The diagram adds Visibility and the three rules.

{{figure: map@who-may-look}}

The cost: a new level is a class and one line where the words become rules, as long as it needs only who is connected. In Java, Visibility.named needs a branch instead.

For example, a side run from the end of the story added ConnectionsOfConnections as `extended`, a level that lets connections of connections look. Iris asked Theo to connect and he accepted, and Maya was set to `extended`. Iris could then look at Maya, and could not once she disconnected from Theo.

A level that needs data we don't pass in, such as a block list, means changing the allows signature and all three rule classes. Next, Theo may look because he is connected, and step 9 settles what he sees the moment he disconnects.

## Step 9: Ask the rule each time someone looks {#at-the-moment}

Maya is at the `connections` level, and Theo may look. Then Theo disconnects. If the rule had kept its own list of viewers, made when Maya chose the level, Theo would still see her skills.

> Think first: Theo disconnects. Then Maya goes `private`, Theo asks to connect, and Maya accepts. What does can_view(theo, maya) answer after the disconnect, and again after the reconnect?

ConnectionsOnly keeps nothing. can_view hands it Relationships each time, and it asks connected(viewer, owner) then.

{{code: ConnectionsOnly.allows}}

So the answer follows the connection. Theo loses sight when he disconnects, and gets it back when they reconnect. Relationships stays the one class that knows who is connected. That's a **single source of truth**: one class owns each fact, and everyone else asks it.

visible_skills is can_view, then the skills or an empty list, as step 8 said.

{{code: Community.visibleSkills}}

| Option | Verdict |
|---|---|
| Take a list of viewers when the level is set | Breaks: in a side run, Theo disconnected and can_view still answered true; Iris connected later and was refused |
| Update every member's rule on each connect and disconnect | Works at a cost: every connection change must find and edit rules, and one missed edit lets the wrong member look |
| Ask Relationships at every look | Our pick |

So far: Maya is at the `connections` level and connected to Theo. Then disconnect(maya, theo) answers true. Now can_view(theo, maya) is false and Theo's visible_skills is empty. Maya's sql still counts 1, from Theo's endorsement in step 7.

Maya goes `private`. Theo asks her to connect, and she accepts: true each, since a level changes only who may look. While she is `private`, Theo may not look. His endorsement of her python answers true, and her connections are theo.

She goes back to `connections`, and Theo may look again: python, sql. Iris still may not.

{{figure: theo-leaves}}

{{fig:theo-leaves}} runs the disconnect two ways. Look at the third cell of each strip: true from the kept list, false from the rule that asks.

In the diagram, ConnectionsOnly asks Relationships. That finishes privacy.

{{figure: map@at-the-moment}}

The cost: each look at the `connections` level is one set lookup.

## The final design {#final}

{{figure: map}}

This is the class diagram, whole. Network passes every call on. Community keeps members by name and checks the rules that need the member list: join, send_request, endorse and can_view.

Relationships decides accept, decline and disconnect from its own maps. A Member owns a Profile, which owns Endorsements, and holds one rule for who may look.

{{figure: theo-endorses}}

{{fig:theo-endorses}} follows Theo endorsing Maya's sql, as in the step on endorsements, from where Network hands it to Community. Look at messages 2 and 3: both checks come before Endorsements changes.

{{figure: theo-looks}}

{{fig:theo-looks}} follows Theo looking at Maya at the end of the story. Look at message 4: the rule asks Relationships at that moment.

## In the interview {#interview}

One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: members, requests, answers, skills, levels, and what a bad call does |
| 12 | Steps 1 to 3: members, requests, who answers |
| 6 | Step 4: connections from both sides |
| 12 | Steps 5 to 7: skills, endorsements, a removed skill |
| 8 | Steps 8 and 9: who may look |
| 7 | A change from Go deeper: follow, block, expiry, in common, or two threads |

Write send_request, accept, endorse and can_view in full. If time runs short, trace Maya's accept of her own request.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing the studio asked for moved a rule into its home.

1. Three members: a map by name behind a thin Network.
2. Maya's request: a list per receiver, checked both ways.
3. Maya's own accept: look only in the answerer's list.
4. Theo's yes: one class writes both sides.
5. sql, then python: a profile that each member owns.
6. Theo's endorsement: a map from skill to names, apart from the list.
7. sql removed: its endorsements go with it.
8. Who may look: a rule object per level.
9. Theo disconnects: the rule asks at every look.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A one-way follow {#follow}

"Members can also follow someone without being connected. How do you add it?"

Today there is one kind of relationship and no hook for another. A follow needs no answer and goes one way, so Relationships gains a map from follower to the members followed, written on one side. Community gains its rules, and Network its methods.

{{figure: follow-edge}}

{{fig:follow-edge}} sets a follow beside a connection. Requests, connections, profiles and levels stay as they are. A kind object, a small object saying whether a relationship needs an answer and goes both ways, is not worth building until a third kind arrives.

### Blocking a member {#block}

"A member can block another. What does a block change?"

One check in Community, asked first by send_request, accept, endorse and can_view, so the check is written once, and a new method must call it. The block list lives beside the connections in Relationships.

{{figure: block-check}}

A block also disconnects the two, and takes any waiting request between them out of both lists. Whether endorsements already given stay or go is a choice to say out loud.

### Requests that lapse after 30 days {#expiry}

"A request should lapse after 30 days. Where does that go?"

A request keeps the time it was sent. Time comes in as an argument, from a clock handed in, and is never read inside a rule.

{{figure: request-clock}}

pending, accept, decline and the either-way check treat a request older than 30 days as never sent. The waiting list then holds a name and a time, not a name alone. A request past the limit is dropped when its list is read, so the lists don't grow without bound.

### Connections in common {#in-common}

"Show how many connections two members have in common."

Each member's set is already kept, so the answer is the intersection of two sets: the names that are in both. Both sides agree because of step 4.

{{figure: in-common}}

{{fig:in-common}} is a side run from the end of the story, once Iris and Theo reconnect: Maya and Iris have theo in common. The cost is at most the size of the smaller set if you loop over it.

### Two requests at once {#two-callers}

"Two requests arrive at the same moment. What can go wrong?"

The tests make one call at a time, so the reference has no lock. A lock lets one caller in at a time. Without one, send_request checks and then writes, and two calls can both pass the check.

{{figure: crossing-requests}}

{{fig:crossing-requests}} ran the reference's own pieces in that order. Both checks passed, then each request was stored in the other's list. A reader between connect's two writes would also see Theo connected to Maya while Maya is not connected to Theo.

{{figure: one-lock}}

The fix is one lock at Network that every call takes, reads too, or a reentrant lock in Community, one the same caller may take again. A plain lock in each Community method waits for ever: visible_skills calls can_view and skills, which would take it again.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a file for each job: Network, Community, Member, Profile, Endorsements, Relationships, and the level rules, in Java behind Visibility.

{{timeplan}}

Build requests and connections first, then skills and endorsements, then the levels. The reviewer asks where each rule lives and what a new level touches.

### In an implementation round {#stage-by-stage}

Connections are the first four steps, endorsements the next three, and privacy the last two.

These cases are checked by hidden tests. They send a request the other way, or let the sender answer. They read a one-sided connection, unsorted endorsers, or a removed skill's endorsements coming back. And they check the owner at `private`, and the `connections` level after a disconnect.
