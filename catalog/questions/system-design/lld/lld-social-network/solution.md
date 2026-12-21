## The question {#question}

A small social network has three members: Rosa, Eli and Jun. They follow each other, post short updates, and read a feed of their own posts and those of the people they follow, newest first. Each chooses who may see their posts. Design the classes behind it.

{{figure: three-members}}

{{fig:three-members}} shows the three just before the last step. Look at Eli's row: he follows nobody and is private now.

The statement asks where the privacy checks sit "so that no post slips past them". A post slips past when it reaches a member who may not see it.

One problem to keep in mind. Eli's fourth post, P-7, is a private note to himself, and Rosa follows Eli. There are three ways a post can reach Rosa: her feed, can_see and describe.

{{figure: three-ways@ways}}

Which of the three would show her P-7, and how many places in the code must know it is private? Step 7 answers for the feed, step 8 for describe.

Your code is checked by 40 fixed tests: 8 shown to you and 32 hidden. They call one class, SocialNetwork, one call at a time, and compare each answer. A name that never joins, zed, checks what a stranger's call does.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| Who is a member, and who can follow whom? | Any non-empty name; capitals count. A follow goes one way, once, never to yourself or a stranger. Unfollowing someone you don't follow is refused. |
| How are posts named, and what is too long? | P-1, P-2 and so on, in the order made. Text is 1 to 30 characters. A refused post uses no number. A time is a whole number on the call, in any order. |
| Whose posts are in a feed, and in what order? | Yours and those of everyone you follow now. Newest time first; for equal times, the later post first. At most the limit, and none for a limit of 0 or less. |
| Who may see a post, and does a new setting reach old posts? | Public, followers or private; everyone starts public. A post keeps the setting it was made under. Followers means those who follow the author when they look. Authors see their own. |
| What kinds of post are there? | Text, photo and link, one numbering for all. A photo is a space-free .jpg or .png name with something before the ending. A link has no spaces and a slash. Each kind has its own line. |
| What if a request can't be met? | Nothing throws. False, the empty string, 0 or an empty list, and nothing changes. |
| How big is it, and is anything random, timed, saved or shared? | A few thousand posts, so a scan on each read is fine. Times come on the calls. Nothing is random or saved, and one call comes at a time. |

These are the calls the tests make, written the Python way; Java spells them addUser, followerCount and so on. Arguments go in the order of the Takes column, and each call is built in the step that needs it.

| Call | Takes, in this order | Returns; when refused |
|---|---|---|
| add_user | a name | true; false |
| follow | the follower, the member to follow | true; false |
| unfollow | the follower, the member followed | true; false |
| follower_count | a member | how many follow them; 0 |
| post | the author, the text, the time | the new post's id; the empty string |
| feed | a member, a limit | post ids, newest first; an empty list |
| set_visibility | a member, a level | true; false |
| can_see | the viewer, a post id | true; false |
| post_of | the author, the kind, the content, the time | the new post's id; the empty string |
| describe | the viewer, a post id | the post's line; the empty string |

So follow(rosa, eli) means Rosa follows Eli.

The reference is our working solution, in Python and Java, and we ran it for every value below. A side run is a run of a copy of it with one part changed, and we say what changed. "n of 40 tests fail" means we ran that copy against the 40 tests and counted its wrong answers.

The reference has no lock, no clock, no disk, no thread and no randomness. Everything lives in memory, so a restart loses every member, follow and post. Every claim below holds one call at a time.

Not now: likes, comments, editing or deleting a post, real photos, a feed kept ready ahead, and two calls at once. Go deeper says where some of these go.

## Step 1: Give the members one owner {#members}

Rosa, Eli and Jun join. A second rosa, or an empty name, must answer false and change nothing, and every later call must find Rosa by her name.

> Know first: A class, such as User, has its own data, its fields, and its own actions, its methods. A map is a lookup from a key to a value: here, from a name to the member with it.

> Think first: Nobody has joined yet. Then come add_user(rosa), add_user(eli), add_user(jun), add_user with the empty name, and add_user(rosa) again. What does each answer, and which class keeps the members?

Network keeps a map from each name to its User, and a User holds only a name for now. add_user checks first: an empty name, or one the map already holds, answers false and adds nothing. Step 6 shows add_user whole.

The tests call SocialNetwork. It keeps nothing and decides nothing: each method passes the call along to Network.

{{code: SocialNetwork.addUser}}

That's the **Facade pattern**: one small class in front that passes calls on, and stays put while the classes behind it change.

Each table of options judges one option a row: it breaks, works at a cost, or is not yet needed. Our pick is the one we build.

| Option | Verdict |
|---|---|
| Treat Rosa and rosa as one name | Breaks: we were told capitals count. In a side run, add_user(Rosa) after rosa answered false, and 1 of 40 tests fails |
| Keep everything in the class the tests call | Works at a cost: add_user works the same, but the one class whose calls may never change would hold the members, the checks and the answers |
| A map from name to User, kept by Network behind a thin SocialNetwork | Our pick |

So far: nobody. rosa, eli and jun answer true; the empty name and rosa again answer false.

This picture is a class diagram: a box per class, a line where one class holds another. It grows with each step.

{{figure: map@members}}

The cost: every call passes through two classes. Next, nothing says yet who follows whom.

## Step 2: Follow one way {#follows}

Rosa follows Eli and Jun, and Jun follows Rosa back. Written on both members, a follow would make Eli follow Rosa without asking, and refuse Jun's own follow as a repeat.

> Think first: Rosa, Eli and Jun have joined, and nobody follows anyone. Then come follow(rosa, eli), follow(rosa, jun), follow(rosa, eli) again, follow(rosa, rosa), follow(rosa, zed) and follow(jun, rosa). What does each answer, and what is each name's follower_count, zed's included?

A follow belongs to the follower: each User gets a set of the names it follows. A set holds each item once, in no order, so a repeat is found by one look.

follow checks that both exist, that they differ, and that the name isn't in the set yet, then adds it. Nothing changes on the member followed. Step 9 shows follow whole. unfollow removes a name that is there, and refuses one that isn't.

{{code: Network.unfollow}}

follower_count counts the members whose set holds the name. zed is in nobody's set, so his answer is 0 with no special case.

{{code: Network.followerCount}}

| Option | Verdict |
|---|---|
| A follow makes both members follow each other | Breaks: we were told a follow goes one way. In a side run, follow(jun, rosa) answered false and follower_count(rosa) was 2; 4 of 40 tests fail |
| Let a member follow themselves | Breaks: in a side run, follow(rosa, rosa) answered true and follower_count(rosa) was 2; 1 of 40 tests fails |
| Keep a followers set beside the following set | Works at a cost: follower_count becomes one look (0 of 40 fail), but every call that changes a follow must keep both sets right |
| A following set on each User, written by the follower's call only | Our pick |

So far: three members, no follows. follow(rosa, eli) and follow(rosa, jun) answer true. Again, follow(rosa, eli) answers false, as do follow(rosa, rosa) and follow(rosa, zed). follow(jun, rosa) answers true, and unfollow(eli, rosa) false.

{{figure: who-follows}}

{{fig:who-follows}} shows the three sets. Look at the counts: one follower each, and 0 for zed. The diagram adds the set to User.

{{figure: map@follows}}

The cost: follower_count walks every member, a few thousand looks at this size. Next, nobody has posted anything.

## Step 3: Number a post only once it is accepted {#posts}

Jun's first post is 31 characters, one too many, and is refused. If the refusal took a number, his good post would be P-3, with a gap where nothing exists.

> Think first: Rosa follows Eli and Jun, Jun follows Rosa, and nobody has posted. Then come post(eli, first light, 10), post(jun, a 31-character text, 12), post(jun, lunch?, 20), post(rosa, hi all, 15), post(zed, x, 5) and post(jun, the empty text, 14). What does each answer?

A Post holds its id, number, author, text and time. Network's publish checks the author and the text first, and only then adds one to its counter and builds the post. A refused post returns before the counter moves.

The post goes in a map from id to post, for direct reads, and at the end of its author's list, for the feed. Its time is only a number on it, so times come in any order. Step 8 shows publish whole.

publish answers no post for a refusal. SocialNetwork's post turns that into the empty string, and a post into its id: the one thing the thin class does itself.

A character is what each language counts as one: Java counts two-byte pieces, and an emoji takes two. So 16 emoji post in Python and are refused in Java; no test has one.

| Option | Verdict |
|---|---|
| Take the next number first, then check the post | Breaks: we were told a refused post uses no number. In a side run, the refusal used P-2, so lunch? was P-3 and hi all P-4; 5 of 40 tests fail |
| Make the id from the number of posts stored | Works at a cost: the same ids today (0 of 40 fail), but each id now depends on no post ever being removed |
| Check first, then number; keep each post in the map and on its author's list | Our pick |

So far: Rosa follows Eli and Jun, and Jun follows Rosa. Eli's first light is P-1, Jun's 31 characters the empty string, his lunch? P-2 and Rosa's hi all P-3. zed's post and the empty text answer the empty string.

{{figure: six-posts}}

{{fig:six-posts}} runs the six calls. Look at the counter after each refused row: it doesn't move. The diagram adds Post, the map and the counter.

{{figure: map@posts}}

The cost: each post is stored once and found from two places. Next, Rosa asks for her feed.

## Step 4: Build the feed when it is read {#feed}

Rosa asks for her feed, but the posts sit on three lists. If she unfollows Jun, his posts must leave her feed, and come back when she follows again.

> Think first: Eli's P-1 is at time 10, Jun's P-2 at 20 and Rosa's P-3 at 15. Rosa follows Eli and Jun. What is feed(rosa, 10), and what is it after unfollow(rosa, jun)?

A new class, Feed, builds a feed when it is asked for. It gathers the reader's own posts and those of each name in her following set, sorts them by time, newest first, and keeps the first limit of them.

That's **fan-out on read**: a feed put together when the reader asks for it, from the posts of the people followed. Nothing is stored ahead, so an unfollow needs no repair: the next read doesn't gather Jun's list.

A sketch of the first version; step 5 adds a second part to the sort, and step 7 a filter:

```java
List<String> build(User viewer, Map<String, User> users, int limit) {
    List<String> ids = new ArrayList<>();
    if (limit <= 0) {
        return ids;
    }
    List<Post> found = new ArrayList<>(viewer.posts);
    for (String name : viewer.following) {
        found.addAll(users.get(name).posts);
    }
    found.sort((a, b) -> Long.compare(b.at, a.at));
    for (int i = 0; i < found.size() && i < limit; i++) {
        ids.add(found.get(i).id);
    }
    return ids;
}
```

```python
def build(self, viewer, users, limit):
    if limit <= 0:
        return []
    authors = [viewer] + [users[name] for name in viewer.following]
    found = [post for author in authors for post in author.posts]
    found.sort(key=lambda post: -post.at)
    return [post.id for post in found[:limit]]
```

Network.feed finds the member first, so a stranger gets an empty list, as does a limit of 0 or less.

| Option | Verdict |
|---|---|
| Push each post into every follower's feed when it is made | Breaks: an unfollow must take the posts out. In a side run with a list per follower, feed(rosa, 10) still held P-2 after the unfollow; this stage's unfollow test fails |
| List posts in the order they were made | Breaks: in a side run, feed(rosa, 10) was P-3, P-2, P-1, Rosa's 15 above Jun's 20; 3 of 40 tests fail |
| Cut with a slice of the first limit posts, whatever the limit | Breaks: a slice to -1 drops only the last one. In a side run without the limit check, feed(rosa, -1) was P-2, P-3; 1 of 40 tests fails |
| Gather, sort and cut on each read | Our pick |

So far: P-1 (Eli, 10), P-2 (Jun, 20), P-3 (Rosa, 15). feed(rosa, 10) is P-2, P-3, P-1, feed(eli, 10) is P-1, and feed(jun, 10) is P-2, P-3.

After unfollow(rosa, jun), feed(rosa, 10) is P-3, P-1; after follow(rosa, jun), P-2, P-3, P-1 again. feed(rosa, 2) is P-2, P-3. Limits of 0 and -1, and zed, give an empty list.

{{figure: rosa-feed}}

{{fig:rosa-feed}} gathers from the three lists. Look at the last strip: after the unfollow, nothing was taken out of anything. The diagram adds Feed.

{{figure: map@feed}}

The cost: every read walks and sorts every post of the reader and of each person she follows, a quick walk at a few thousand posts. Next, two posts share a time.

## Step 5: Break a tie with the post number {#order}

Jun posts again at 20, the time of his lunch? post. We were told the later post comes first, but a sort on time alone leaves the two as they were gathered: P-2, then P-4.

> Think first: Rosa follows Eli and Jun. Her feed holds P-1 (Eli, 10), P-2 (Jun, 20) and P-3 (Rosa, 15). Jun posts again at 20 and gets P-4. What is feed(rosa, 10), and what decides between P-2 and P-4?

The sort gets two parts: the time, newest first, and then the post number, highest first. The second part is a **tie-breaker**: a second part of a sort that decides between two items the first part calls equal.

Numbers never repeat, so no two posts compare equal, and the feed is the same on every run in both languages. Python sorts on the pair (minus the time, minus the number); Java compares times backwards, then numbers.

The number says nothing about time. Eli's next post, late, is P-5 at time 8, so it goes last. Test times pass four billion, so Java keeps them in a long, a whole-number type that big.

| Option | Verdict |
|---|---|
| Sort on time, and leave ties to the sort | Breaks: we were told the later post wins a tie. In a side run, feed(rosa, 10) was P-2, P-4, P-3, P-1; 1 of 40 tests fails |
| Sort on the post number alone, since later posts are newer | Breaks: times come in any order. In a side run, P-5, at time 8, came first; 3 of 40 tests fail |
| Time first, then number, both newest first | Our pick |

So far: P-1 (10), P-2 (20), P-3 (15). Jun's again is P-4, and feed(rosa, 10) is P-4, P-2, P-3, P-1; feed(rosa, 2) is P-4, P-2. Eli's late is P-5, and feed(rosa, 10) is P-4, P-2, P-3, P-1, P-5.

{{figure: jun-pair}}

{{fig:jun-pair}} sorts Jun's two posts two ways. Look at the middle strip: time alone keeps the order they were gathered in. In the diagram, Feed sorts on two parts, which finishes the first stage.

{{figure: map@order}}

The cost: nothing beyond the sort the feed already does. Next, Eli wants some posts seen only by his followers, and some by nobody else.

## Step 6: Fix each post's audience when it is made {#audience}

Eli switches to followers and posts P-6, then to private and posts P-7. A read that looked at his setting now would turn his public P-1 private too, yet a post keeps its setting.

> Think first: Rosa follows Eli and Jun, Jun follows Rosa, and Eli follows nobody. Eli's P-1 was posted public. He sets followers and posts P-6, then sets private and posts P-7. Who of Rosa, Jun and Eli may see each post, and what changes for P-6 when Rosa unfollows Eli?

Who may see a post is a small object with one method, allows(viewer, author). Everyone answers yes, OnlyMe no, and Followers yes if the viewer follows the author at that moment.

{{code: Followers}}

A member holds the audience their new posts get, public at first. Each post takes it when made and keeps it, so a new setting reaches only later posts. Followers checks the follow when asked, so P-6 tracks Rosa's follow.

That's the **strategy pattern**: a swappable object that holds one rule, so the code that asks never names the rule. In Java the three share an interface, Audience: a list of methods a class promises to have. In Python any object with allows will do.

```java
interface Audience {
    boolean allows(User viewer, User author);
}
```

```python
AUDIENCES = {"public": Everyone(), "followers": Followers(), "private": OnlyMe()}
```

The level words become audiences through a table: AUDIENCES in audiences.py in Python, a map on Network filled in its constructor in Java. set_visibility looks the word up, and refuses a member or word it doesn't find.

{{code: Network.setVisibility}}

add_user gives each new member the public audience.

{{code: Network.addUser}}

can_see finds the viewer and the post, lets the author through, then asks the post's audience. Step 7 moves those two tests into a class of their own.

| Option | Verdict |
|---|---|
| A word on the post, and an if for each level wherever it is read | Works at a cost: each new level edits every place that reads the word |
| Read the author's current setting when the post is read | Breaks: we were told a post keeps its setting. In a side run, once Eli was private, can_see(jun, P-1) and can_see(rosa, P-6) answered false; 4 of 40 tests fail |
| Store the names of the followers on the post when it is made | Breaks: we were told followers are counted when they look. In a side run, after unfollow(rosa, eli), can_see(rosa, P-6) was still true; 2 of 40 tests fail |
| Followers means the author follows the viewer | Breaks: Eli follows nobody, so in a side run can_see(rosa, P-6) answered false; 6 of 40 tests fail |
| An object per level, kept on the post when it is made | Our pick |

So far: P-1 to P-5, all public. set_visibility(eli, followers) answers true; P-6 follows. can_see(jun, P-6) is false, can_see(rosa, P-6) true. Private, with a capital, answers false; private answers true, and P-7 follows.

can_see(rosa, P-7) is false and can_see(eli, P-7) true. can_see(rosa, P-6) and can_see(jun, P-1) stay true. After unfollow(rosa, eli), can_see(rosa, P-6) is false and P-1 true; she follows again, and P-6 is true. zed, and an unknown P-99, give false.

{{figure: eli-posts}}

{{fig:eli-posts}} puts Eli's three posts against three viewers. Look at P-6's row: true for Rosa, false once she unfollows. The diagram adds the audiences.

{{figure: map@audience}}

The cost: one small class a level, and allows never gets the post, so a rule that needs it means changing allows. And can_see refuses Rosa P-7, but her feed never asks.

## Step 7: Ask one gate on every road to a post {#gate}

can_see(rosa, P-7) answers false, yet feed(rosa, 10) lists P-7 first, because the feed never asks. That is a post slipping past.

> Think first: Rosa follows Eli and Jun. Her gathered posts, newest first, are Eli's P-7 (private) and P-6 (followers), then P-4, P-2, P-3, P-1 and P-5, all public. What must feed(rosa, 2) return, and should the feed filter or cut first?

The question "may this viewer see this post?" moves into one class, Access, with one method. The author always may; otherwise the post's audience answers. Step 9 shows it whole. Network.can_see finds the viewer and the post, and asks Access.

{{code: Network.canSee}}

The feed asks Access about every post it gathers, then sorts and cuts, so a hidden post never uses up a place in the limit. This is Feed.build whole; in Java a private helper, gather, keeps one author's posts that Access lets through.

{{code: Feed.build}}

That's an **authorization check**: one place that decides whether a member may see a thing, which every road to it passes.

{{figure: three-ways}}

{{fig:three-ways}} shows the roads. Look at the last strip: both roads built so far ask the gate.

| Option | Verdict |
|---|---|
| Leave the feed as it is; can_see already checks | Breaks: we were told the feed lists only what its member may see. In a side run, feed(rosa, 10) started with P-7; 3 of 40 tests fail |
| Cut to the limit, then drop the hidden posts | Breaks: we were told the limit counts only shown posts. In a side run, feed(rosa, 2) was P-6 alone; 1 of 40 tests fails |
| Copy the audience check into the feed | Works at a cost: the same answers today, but two copies of one rule, and the next rule must go into both |
| One Access class that the feed and can_see both ask | Our pick |

So far: P-7 private, P-6 followers, the rest public; Rosa follows Eli and Jun. feed(rosa, 10) is P-6, P-4, P-2, P-3, P-1, P-5, with no P-7, and feed(rosa, 2) P-6, P-4. feed(eli, 10) is P-7, P-6, P-1, P-5, and feed(jun, 10) P-4, P-2, P-3.

{{figure: two-newest}}

{{fig:two-newest}} asks for Rosa's two newest both ways. Look at the middle strip: cut first, only one post is left. The diagram adds Access, which finishes the second stage.

{{figure: map@gate}}

The cost: the feed asks the gate once for every post it gathers, a few thousand at most. Next, Jun wants to post a photo and Rosa a link.

## Step 8: Let each kind check and show its content {#kinds}

Jun posts a photo and Rosa a link. A photo named .jpg alone, or a link with no slash, must be refused without a number, and describe must show each kind in its own line.

> Think first: P-1 to P-7 exist, Eli's P-7 is private, and Rosa follows Eli and Jun. Jun posts the photos beach.jpg, .jpg, Beach.JPG and "my beach.png". Rosa posts the link notes/today, the link no-slash, then the text morning. Which get ids, and what is describe(rosa, P-7)?

A kind is a small object with two methods: valid says whether the content is acceptable, and describe gives its line. Text, Photo and Link each hold their own rule.

{{code: Photo}}

Text takes 1 to 30 characters and shows them as they are. Link takes a space-free target with a slash and shows it after [link]. In Java the three share an interface, PostKind; in Python any object with both methods will do.

```java
interface PostKind {
    boolean valid(String content);

    String describe(String content);
}
```

```python
KINDS = {"text": Text(), "photo": Photo(), "link": Link()}
```

A table maps each name to its kind: KINDS in kinds.py in Python, a map filled in the Network constructor in Java. publish looks the kind up and has it check the content, then numbers the post. A name not in the table, such as video or Text, is refused.

{{code: Network.publish}}

Post now holds its kind, the field added last.

{{code: Post}}

post is post_of with the kind text, so both share one numbering. describe asks the gate first, then the kind for its line, and SocialNetwork turns a refusal into the empty string.

{{code: Network.describe}}

{{code: SocialNetwork.describe}}

A new kind is a new class and one more table entry: a KINDS entry in kinds.py, or a kinds.put line in the Java constructor. That's the **open-closed principle**: open to new kinds of a thing, closed to edits of the code that already works. The feed and the gate never change.

| Option | Verdict |
|---|---|
| A subclass of Post for each kind | Works at a cost: the same fields in each, differing by one rule and one line |
| A switch on the kind name in post_of and describe | Works at a cost: every new kind edits both switches |
| describe reads the kind's line straight away | Breaks: we were told a post the viewer may not see shows as the empty string. In a side run, describe(rosa, P-7) was note to self; 3 of 40 tests fail |
| A photo is any space-free name ending in .jpg or .png | Breaks: we were told something must come before the ending. In a side run, .jpg was P-9, so notes/today became P-10; 1 of 40 tests fails |
| A small object per kind, found by name in one table | Our pick |

So far: P-1 to P-7. beach.jpg is P-8; .jpg, Beach.JPG and "my beach.png" give the empty string. notes/today is P-9; no-slash, video and Text give the empty string. morning is P-10.

For Rosa, describe gives [photo] beach.jpg for P-8 and [link] notes/today for P-9. It gives hi all for P-3, and the empty string for P-7. describe(eli, P-7) is note to self, and zed and P-99 get the empty string. feed(rosa, 3) is P-10, P-9, P-8.

{{figure: three-kinds}}

{{fig:three-kinds}} is the table of kinds. Look at the last two rows: a name not in the table is refused before any rule runs. The diagram adds the kinds, which finishes the third stage.

{{figure: map@kinds}}

The cost: a class for each kind, however small. Next, Jun and Rosa fall out.

## Step 9: Let a block cut the follows and close the gate {#blocks}

The interviewer adds blocking. Jun blocks Rosa while each follows the other, yet today Rosa could still read his public photo, and either could follow again.

> Think first: Rosa follows Eli and Jun, Jun follows Rosa, and Eli follows nobody. Jun's P-8 is a public photo. Jun calls block(jun, rosa), then Rosa calls block(rosa, jun). What do follow(rosa, jun), can_see(rosa, P-8) and can_see(eli, P-8) answer, and what are Rosa's and Jun's follower counts?

The new call is block(user, other): the member who blocks, then the one blocked. It answers false for a stranger, oneself or a repeat. Blocking is state on the blocker: a set of blocked names, User's last field.

{{code: User}}

block adds the name, then removes any follow between the two, both ways. A block is never undone, and each can block the other separately.

{{code: Network.block}}

follow now refuses while either has blocked the other.

{{code: Network.follow}}

The gate gets one test after the author's: if either has blocked the other, no. The cut takes the two out of each other's feeds; the gate's test stops can_see and describe. No post is touched.

{{code: Access.canSee}}

| Option | Verdict |
|---|---|
| Cut the follows, and let the gate be | Breaks: we were told even public posts are hidden. In a side run, can_see(rosa, P-8) answered true and describe(rosa, P-2) was lunch?; 2 of 40 tests fail |
| Cut only the blocker's follow | Breaks: we were told both ways. In a side run, Rosa still followed Jun until she blocked him too; the test where one member alone blocks fails, 1 of 40 |
| Let a blocked member follow again | Breaks: we were told follow answers false. In a side run, follow(rosa, jun) answered true; 3 of 40 tests fail |
| Delete the blocked member's posts | Breaks: we were told nobody else is affected. In a side run, once Rosa blocked Jun back his P-8 was gone, so can_see(eli, P-8) answered false; 3 of 40 tests fail |
| A blocked set on the member, the follows cut, and one test in the gate | Our pick |

So far: Rosa and Jun follow each other. block(jun, rosa) answers true; then follow either way answers false, and so does the same block again. block(rosa, jun) answers true; block(rosa, rosa) and block(rosa, zed) false.

can_see(rosa, P-8) and can_see(jun, P-9) are false, and describe(rosa, P-2) the empty string. feed(rosa, 10) is P-10, P-9, P-6, P-3, P-1, P-5, and feed(jun, 10) P-8, P-4, P-2. can_see(eli, P-8) is true, and Rosa's and Jun's follower counts are 0.

{{figure: jun-and-rosa}}

{{fig:jun-and-rosa}} shows the block. Look at the last strip: only Rosa loses Jun's photo.

{{figure: blocks-change}}

{{fig:blocks-change}} is what blocking touched; the rest stays. The diagram adds the blocked set.

{{figure: map@blocks}}

The cost: one more set on each member, and one more test on every read.

## The final design {#final}

{{figure: map}}

This is the class diagram, whole: SocialNetwork passes every call on. Network keeps the members and posts and checks every request before it changes anything. Feed builds each feed on read, and Access is the one gate the feed, can_see and describe all ask. Each post keeps its own audience and kind.

{{figure: feed-of-three}}

{{fig:feed-of-three}} follows feed(rosa, 3) just before the blocks. Look at message 4: OnlyMe keeps Eli's P-7 out, and the answer is P-10, P-9, P-8.

{{figure: photo-read}}

{{fig:photo-read}} follows describe(rosa, P-8) at the same moment. Look at messages 2 and 4: the gate answers before the kind writes the line.

## In the interview {#interview}

One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: members, follows, posts, the feed's order, settings, kinds, and what a bad call does |
| 15 | Steps 1 to 5: members, follows, numbered posts, the feed and its tie |
| 12 | Steps 6 and 7: an audience per post, and one gate |
| 8 | Step 8: kinds of post |
| 5 | Step 9: blocking |
| 5 | A change from Go deeper: a poll, close friends, a ready feed, deleting, or two calls at once |

Write publish, Feed.build and Access.canSee in full. Short of time, trace Rosa's two newest with Eli's private note on top.

What each level should show:

{{levels}}

## Recap {#recap}

1. Three members: a map by name behind a thin SocialNetwork.
2. Rosa follows Eli: a set on the follower, one way.
3. A post too long: check first, then number.
4. Rosa's feed: gathered on each read, so an unfollow needs no repair.
5. Two posts at one time: the post number breaks the tie.
6. Eli goes private: each post keeps the audience it was made with.
7. P-7 in the feed: one gate that every road asks.
8. A photo and a link: a small object per kind, found by name.
9. Jun blocks Rosa: the follows cut, and one more test in the gate.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A poll post {#new-kind}

"A poll post arrives, with its own content rule and its own display line. What changes?"

A new class, Poll, with valid and describe, and one table entry: a KINDS entry in kinds.py in Python, Poll.java and one kinds.put line in the Network constructor in Java.

{{figure: poll-post}}

In a side run, Poll split its content on a bar, |, and wanted a question and two or more answers. post_of(rosa, poll, lunch?|pizza|soup, 60) was P-11; lunch?|pizza and lunch?||soup were refused. describe(eli, P-11) was [poll] lunch? pizza or soup, and Jun, blocked, got the empty string.

Feed, Access and Post didn't change. Votes would be new state, with calls of their own.

### A close friends list {#close-friends}

"Members want a close friends list, and some posts only for the people on it. How would you add that?"

The list belongs to its owner, so User gains a set of names and Network calls to add and remove one. A new audience, CloseFriends, asks whether the viewer is on the author's list. allows already gets the author, so it stays.

{{figure: close-list}}

In a side run after the main run, Rosa added Eli and Jun and posted P-11 for close friends. Eli could see it, though not in his feed, as he doesn't follow her; Jun, blocked, could not. Taken off the list, Eli could no longer see it.

### A feed kept ready {#feed-scale}

"A member follows thousands of people and the feed is slow. What would you change?"

Keep a list for each member, and push each new post into its author's followers' lists when it is made. A read is then one short list, and the work moves to posting, one write per follower.

{{figure: ready-feed}}

The list goes stale. A side run that still asked the gate on read failed 3 of 40 tests: after unfollow(rosa, jun), P-2 stayed. Checking the follow on read too, 2 of 40 failed: a new follower got no older posts.

So a ready feed still checks the gate and the follow on each read, and fills in a new follow's older posts. An author with millions of followers is usually read live instead.

### Deleting a post {#delete-post}

"Authors want to delete a post. What changes?"

A new method takes the post out of the map and its author's list; only the author may call it. The gate, the feed and describe stop finding it with no change of their own.

{{figure: deleted-post}}

In a side run after the main run, Eli's delete of P-3 was refused and Rosa's worked once. Her next post was P-11: the counter never goes back. With the id taken from the map's size, it was P-10 again, and her feed listed P-10 twice.

### Two calls at once {#two-callers}

"Two members post at the same moment. What can go wrong?"

A thread is a line of work running at once with others in one program. The tests make one call at a time, so the reference has no lock, a guard that lets one thread in at a time.

{{figure: two-posts-at-once}}

{{fig:two-posts-at-once}} ran the reference's own pieces in that order. Both posts read the counter as 10, both became P-11, and the map kept only the second. A follow made while a feed walks the same set stops the walk with an error, in Python always, in Java on a best-effort basis.

The fix is one lock on Network, taken by every method, reads too. A lock in publish alone would not cover the walk.

### What each call costs {#costs}

Most calls are a few looks in a map or a set. follower_count walks every member; a followers set would make it one look, and one more thing to keep right. A feed walks, checks and sorts every post of the reader and the people followed: fine at a few thousand, and the ready feed above at millions.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a file for each class, with two interfaces in Java.

{{timeplan}}

Build members, follows, posts and the feed first, with its tie; then audiences and the gate, kinds, and blocks last. The reviewer asks where a new kind goes and where the check on who may see a post lives.

### In an implementation round {#stage-by-stage}

Follow and post is steps 1 to 5, who may see steps 6 and 7, kinds step 8, and blocks step 9. The hidden tests catch a refused post that took a number, equal times and a negative limit. They catch a lost setting, a hidden post in the limit, a photo named .jpg, and one follow cut. None catches a blank name refused, text of spaces refused, or a .jpeg photo taken.
