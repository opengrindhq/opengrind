## The question {#question}

Programmers on a site help each other. A user asks a question, and other users answer it. Questions and answers are posts: things a user writes, each with an id. Any user may vote on a post once, up or down.

A post's score is the sum of its votes, with up counting 1 and down -1. A question shows its answers best first. Its author may accept one answer, marking it as the one that solved the problem.

{{figure: site}}

Over one morning, Ann asks "Why is my loop slow", and the site names it Q-1. Bo answers it with A-1, Cy with A-2 and Dee with A-4. A-3 is Dee's answer to Bo's own question, Q-2. Answer numbers run across all questions, so Q-1 has no A-3.

1. Ann's first try has an empty title, and Cy's first answer goes to the wrong place.
2. Cy and Dee vote on Bo's A-1. Dee changes her mind, then takes her vote back.
3. Ann tries to vote on her own question.
4. Eve and Fay vote A-4 up.
5. Ann accepts A-2, then changes to A-1.
6. Later in the round, Eve comments on A-1.

Keep one problem in mind. After Eve's and Fay's votes, A-4 scores 2, and A-1 and A-2 score 1 each. Ann must see the three in one order, the same every time. Step 7 says which.

Your code must pass 45 tests in four stages, or groups: posting (10 tests), voting (12), best answers first (13) and comments (10). Each test makes one QaSite, the class the tests call, and calls it one call at a time. Its name is short for questions and answers.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| How are posts named, and does a refused post use up a number? | Q-1, Q-2 for questions and A-1, A-2 for answers, each kind counted on its own in the order made. Answer numbers run across all questions. A refused post uses no number. |
| What must a post contain, and what can an answer be posted to? | An author and a text that aren't the empty string. The same text may be posted again. An answer goes only to a question that exists. |
| How does voting work? | A vote is 1 or -1, one per user on each post. The same vote again is refused, the other one replaces it, and nobody votes on their own post. A vote can be taken back, then cast again either way. |
| What is a post's score? | The sum of the votes it holds right now. A post that doesn't exist scores 0. |
| In what order are a question's answers shown? | The plain list, answers, keeps the order posted. The best-first list, ranked_answers, puts the accepted answer first, then the highest score first. A tie goes to the answer posted earlier. |
| Who can accept an answer? | Only the author of its question, one answer at a time. A new choice replaces the old; the same one again is refused. |
| Will there be other kinds of post? | Yes. Later in the round, users comment on questions and answers, and vote on the comments too. |
| What about bad requests, two calls at once, and saving? | Nothing throws. One call comes at a time, nothing is saved, and nothing is random. |

These are the calls, with the tests' names. The last two arrive with comments.

| Call | Takes | Says; when refused |
|---|---|---|
| post_question | author, title | the new id, Q-1 and so on; the empty string |
| post_answer | author, a question's id, body | the new id, A-1 and so on; the empty string |
| answers | a question's id | its answers' ids, in the order posted; an empty list |
| vote | user, a post's id, value | true; false |
| unvote | user, a post's id | true; false |
| score | a post's id | the sum of its votes; 0 |
| ranked_answers | a question's id | its answers' ids, best first; an empty list |
| accept | user, an answer's id | true; false |
| post_comment | author, a post's id, body | the new id, C-1 and so on; the empty string |
| comments | a post's id | its comments' ids, in the order posted; an empty list |

A call is written name(arguments), with the arguments in the order of the Takes column. Users are lower case in calls, so ann is Ann. A vote's value is 1 for up and -1 for down. A refused call changes nothing and never throws.

These are Python's names. Java spells them postQuestion, rankedAnswers and so on, and the code below uses whichever language you read.

We leave out accounts, logins and profiles: a user is only a name that comes with each call. Editing, search, pages and notifications are out too. Nothing is saved to disk.

## Step 1: Start with a post {#one-post}

Ann asks "Why is my loop slow", and Bo answers it. Nothing yet holds either post, or says which question Bo's answer belongs to.

> Think first: The prompt names users, questions, answers, votes and scores. Which of them need a class, and why?

The prompt is full of nouns. Give a class only to one that holds something or does something the site must remember. The table below goes through them.

{{figure: nouns}}

A user holds one thing, a name, and does nothing the site keeps. So a user is a name that comes with each call: post_question(ann, ...) says who asks. Votes and scores wait for step 4.

A question and an answer hold the same things: an id, an author and a text. An answer also has a parent, the id of the question it belongs to, and a question's parent is the empty string. So one shared class, Post, holds both, with its kind as a word, "question" or "answer". Each of these is a field, a value every Post keeps.

| Option | Verdict |
|---|---|
| A class each for User, Question, Answer, Vote and Score | Works, but a User holds one name, and a Score is a sum of votes. Neither does anything a name or a sum can't |
| Question and Answer as two classes with nothing shared | Costs more: the id, the author and the text are written twice, and every lookup has two places to try |
| One Post class, with its kind as a word | Our pick |

The prompt also asks about interfaces. An interface is a Java type that lists the methods a class must have. No post has a method yet, so there is nothing for one to list.

A sketch of the first Post; step 9 adds one field:

```java
class Post {
    final String id;
    final String kind;
    final String author;
    final String text;
    final String parent;

    Post(String id, String kind, String author, String text, String parent) {
        this.id = id;
        this.kind = kind;
        this.author = author;
        this.text = text;
        this.parent = parent;
    }
}
```

```python
class Post:
    def __init__(self, id, kind, author, text, parent):
        self.id = id
        self.kind = kind
        self.author = author
        self.text = text
        self.parent = parent
```

We add a class, Forum, that keeps every post in a map: a lookup from a key to a value, here from id to post. In Java it is a LinkedHashMap, a map that keeps the order keys went in. In Python it is a dict, Python's own map. Forum makes every post and decides what each request may do.

QaSite is a **facade**: one thin class in front that passes each call on, so the classes behind it can change. It holds one Forum. The class figure below writes a map as `Map<id, Post>`, from id to post. Its arrows' words, such as owns and knows, are labels only.

{{figure: map@one-post}}

One class serves two kinds of post, so a question carries an empty parent. And Ann's first try has an empty title. Nothing yet says what id her real question gets after it.

## Step 2: Give out ids after the checks {#ids}

Ann's first try has an empty title, and it must be refused. If the forum takes a number before it checks, the refused try uses Q-1. Her real question becomes Q-2, and Bo's answer to Q-1 finds no question.

> Think first: Ann's first question has an empty title and is refused. Then she asks "Why is my loop slow", and Bo answers it. What ids should the two good posts get, and what makes sure of it?

Check first, then number. The forum checks the author and the title, and only then asks for an id. It keeps a counter, a number that goes up by one, for each letter, in a map called made. nextId adds one to the letter's counter and builds the id.

{{code: Forum.nextId}}

This is a sketch of the first askQuestion, before step 3 gives questions a class of their own. Every check comes before nextId, so a refused post never reaches a counter.

```java
Post askQuestion(String author, String title) {
    if (author.isEmpty() || title.isEmpty()) {
        return null;
    }
    Post question = new Post(nextId("Q"), "question", author, title, "");
    posts.put(question.id, question);
    return question;
}
```

```python
def ask_question(self, author, title):
    if not author or not title:
        return None
    question = Post(self._next_id("Q"), "question", author, title, "")
    self.posts[question.id] = question
    return question
```

A refused post comes back as nothing: null in Java, None in Python. QaSite turns nothing into the empty string, so the forum's rules never deal in empty strings.

{{code: QaSite.postQuestion}}

{{code: QaSite.id}}

{{figure: numbers}}

{{fig:numbers}} runs the three calls. The empty title fails its check, and both counters stay at 0. Ann's real question takes Q to 1, so it is Q-1. Bo's answer takes A to 1, so it is A-1.

A slip is a wrong version of one rule. To test one we use a side run: a copy of our solution with that slip, run on the tests. The finished solution passes all 45, and every count below comes from such a run. "2 of the 10 fail" means 2 of the 10 posting tests.

Two slips fail. Taking the number before the check makes Ann's real question Q-2, so Bo's answer to Q-1 is refused: 2 of the 10 fail. One counter for every post breaks the rule that each kind counts on its own. Bo's answer is A-2, and 9 of the 10 fail.

{{figure: map@ids}}

A counter only grows, so a number is never given out twice. Next, Cy is about to send an answer to A-1, which is an answer, not a question.

## Step 3: Keep the answers in their question {#answers}

Cy posts "No, use a set" to A-1, Bo's answer. A forum that finds the target among all posts would take it as A-2, and answers(A-1) would list it. We were told an answer goes only to a question.

> Think first: Ann's question is Q-1, and Bo's answer to it A-1. Cy posts an answer to A-1, then one to Q-1. What does each post get, and what does answers(A-1) say?

Only a question takes answers. So a Question is a Post with more: a list of its answers, in the order posted. This is **inheritance**: one class built on another, keeping all it has and adding more. Question is a subclass of Post, so a Question can go anywhere a Post can, such as the forum's map of posts.

A sketch of the first Question; step 8 adds one field:

```java
class Question extends Post {
    final List<Post> answers = new ArrayList<>();

    Question(String id, String author, String title) {
        super(id, "question", author, title, "");
    }
}
```

```python
class Question(Post):
    def __init__(self, id, author, title):
        super().__init__(id, "question", author, title, "")
        self.answers = []
```

The forum keeps a second map with only the questions. Its answer method looks there, so Cy's post to A-1 finds nothing and is refused before any number is used. Its askQuestion now makes a Question and writes it into both maps.

{{code: Forum.askQuestion}}

{{code: Forum.answer}}

{{code: Forum.answersOf}}

answersOf returns a copy of the list, so a caller can't change the question's own. An id that isn't a question gets an empty list. QaSite.answers passes the call on, and QaSite's ids turns the posts into their ids.

{{figure: five-posts}}

{{fig:five-posts}} lands five posts. Cy's post to A-1 is refused and uses no number. Then Cy's answer to Q-1 is A-2, Bo's new question Q-2, Dee's answer to it A-3, and her answer to Q-1 A-4. So answers(Q-1) is [A-1, A-2, A-4], and answers(A-1) is [].

One slip gives every post a list of answers and looks the target up among all posts. Then Cy's post to A-1 becomes A-2, answers(A-1) lists it, and 1 of the 10 posting tests fails. Finding a question's answers by scanning every post for its parent passes every test. But each list walks every post ever made.

{{figure: map@answers}}

Two maps now hold the same questions, and every question is written into both. And Cy and Dee both like A-1, but nothing records a vote.

## Step 4: Keep the votes, not a score {#vote-store}

Cy votes A-1 up, Dee votes it up, then Cy votes up again, and Dee changes her mind to down. Cy's second vote must be refused. After Dee's switch, A-1 must score 0: Cy's up and Dee's down.

> Think first: Bo's A-1 has no votes yet. Cy votes it up, Dee up, Cy up again, then Dee down. What does each vote say, what does A-1 score after the third and the fourth, and what must you store to get it?

| Option | Verdict |
|---|---|
| A number on each post, one more for up and one less for down | Breaks: it can't tell Cy's second vote from a new one |
| The votes, and a running total beside them | Works, with two things to keep in step |
| The votes only, summed when asked | Our pick |

Votes, a new class, keeps who voted what. It holds a map from a post's id to a second map, from user to value: byTarget in Java, by_target in Python. A user has one entry in that second map, so at most one vote on a post.

Forum's vote calls the method cast on Votes, and step 6's unvote will call retract. cast refuses the value the user already has. Otherwise it writes the value, replacing the other one if there was one.

{{code: Votes.cast}}

score adds up the values held now.

{{code: Votes.score}}

The votes are the **source of truth**: the one place a fact is kept, so everything else is worked out from it. A score is never stored; it is read off the votes. So Dee's switch moves the score by two, from 2 to 0, with no code for switches.

Votes sees only ids, never a post. For now the forum hands each vote straight to Votes; step 5 adds its checks.

{{figure: tally}}

{{fig:tally}} runs the four votes. A number on the post takes Cy's second up, and ends at 2. The votes held refuse it, and end at Cy up and Dee down, which sums to 0.

Take a slip with only a number on the post, which can't take a vote back either. Cy's second vote says true, and A-1 scores 3, then 2 after Dee's switch. Of the 22 posting and voting tests, 5 fail.

A running total beside the votes works only if a switch moves it by the new value less the old. Dee goes from 1 to -1, so the total moves by -1 less 1, which is -2. A total that just adds the new value leaves A-1 at 1, and 3 of the 22 fail.

{{figure: map@vote-store}}

score walks every vote on the post each time it is asked. And Ann votes up her own question, but Votes has no idea who wrote Q-1.

## Step 5: Check a vote before the store sees it {#vote-checks}

Ann votes up her own Q-1, and Bo his own A-1. Eve votes A-2 with a 2, a vote comes in on A-2 with an empty user, and Eve votes on Q-9, which doesn't exist. Votes would take every one: it knows a user, an id and a value, nothing more.

> Think first: Ann votes up her own Q-1, Eve votes Cy's A-2 with a 2, and Eve votes on Q-9, which doesn't exist. Which part can tell that each is wrong?

The forum knows who wrote what, so the forum checks. Forum.vote finds the post, then refuses four things before Votes is called:

1. a post that doesn't exist;
2. an empty user;
3. a value that isn't 1 or -1;
4. the post's own author.

{{code: Forum.vote}}

So Votes keeps its one rule, one vote each, and never learns what a post is. This is **separation of concerns**: each part keeps the rules it has the facts for, and no others.

score needs no check. An id with no votes sums to 0, so Q-9 scores 0.

{{code: Forum.score}}

QaSite.vote and QaSite.score pass the calls on.

{{figure: six-votes}}

{{fig:six-votes}} runs the six votes. The first five are refused, each by one check. Ann's vote on A-2 is true: she may vote on other users' answers to her question.

Letting Votes check the author would work, but Votes must then be told every post's author, so it knows about posts after all.

Two slips fail, each against the 22 posting and voting tests. Skipping the empty-user check lets that vote count, so after Ann's vote A-2 scores 2, not 1: 1 fails. Another slip skips the check that the post exists, and looks the author up only when there is a post. Eve's vote on Q-9 says true and score(Q-9) 1: 1 fails.

{{figure: map@vote-checks}}

The forum's vote now holds four rules, and Votes trusts that they ran. And Dee wants her vote on A-1 gone, not reversed.

## Step 6: Take a vote back {#take-back}

Dee voted A-1 down, and now wants no vote on it at all. A second down is refused, and an up is a vote she doesn't mean.

> Think first: A-1 holds Cy's up and Dee's down, so it scores 0. Dee calls unvote on A-1, then again. What do the two calls say, what does A-1 score, and what may Dee do next?

unvote asks Votes to take the user's entry out of the post's map, with retract. retract says true if there was an entry, and false if not. Votes is finished here, so this is all of it:

{{code: Votes}}

{{code: Forum.unvote}}

Nothing else needs checking. Only real posts ever get votes, because Forum.vote makes sure, so an unknown id has nothing to take back. After an unvote the user has no vote, and may cast either value again. The score follows, because it is a sum.

{{figure: ballot}}

{{fig:ballot}} is one user's vote on one post. A vote of 1 or -1 moves between no vote, up and down, and unvote goes back to no vote from either.

So unvote(dee, A-1) is true, and A-1 scores 1, Cy's vote alone. A second unvote is false, and so is unvote(eve, Q-9).

Two slips fail, each against the 22 posting and voting tests. Taking back by voting the other way leaves A-1 at 2, and the second unvote says true: 2 fail. Setting the vote to 0 and keeping the entry makes the second unvote true: 1 fails.

{{figure: map@take-back}}

A post's map stays behind, empty, once its last vote is gone. Meanwhile Eve and Fay vote A-4 up, but Q-1's answers still come out in posting order, not best first.

## Step 7: Sort the answers when asked {#ranked}

Eve and Fay vote A-4 up. Now A-4 scores 2, and A-1 and A-2 score 1 each. So ranked_answers(Q-1) must put A-4 first and give the tie an order, and answers(Q-1) must still say A-1, A-2, A-4.

> Think first: Q-1's answers, in posting order, are A-1, A-2 and A-4. A-4 scores 2, and the other two 1 each. What do ranked_answers(Q-1) and answers(Q-1) say, and what decides the tie?

Work the order out when someone asks, and change nothing. A small class, Ranking, copies the question's answers and sorts the copy by score, highest first. The forum owns one Ranking and passes it the question and the votes.

A sketch of the first rank; step 8 gives the whole method:

```java
List<Post> rank(Question question, Votes votes) {
    List<Post> ordered = new ArrayList<>(question.answers);
    ordered.sort((a, b) -> Integer.compare(votes.score(b.id), votes.score(a.id)));
    return ordered;
}
```

```python
def rank(self, question, votes):
    ordered = list(question.answers)
    ordered.sort(key=lambda a: -votes.score(a.id))
    return ordered
```

{{code: Forum.rankedAnswersOf}}

{{figure: order}}

{{fig:order}} sorts Q-1's three answers. A-4 leads with 2. A-1 and A-2 tie at 1, and come out in posting order. So ranked_answers is [A-4, A-1, A-2], and answers is still [A-1, A-2, A-4].

The tie needs no code, because both languages' sorts are a **stable sort**: a sort that leaves items that compare equal in the order they came in. Java's List.sort and Python's list.sort both are. The copy starts in posting order, so a tie keeps it.

Three slips, each against the 35 tests before comments:

- Keeping each question's answers sorted, sorted again on every vote, moves the plain list. answers(Q-1) is no longer [A-1, A-2, A-4]: 1 fails.
- Sorting low to high, then reversing the list, flips the tie to [A-4, A-2, A-1]: 5 fail.
- Breaking ties by the ids as text puts "A-10" before "A-9". No test catches it. A case in the practice list does, with A-9 and A-10 tied.

{{figure: map@ranked}}

Every call sorts the answers and sums each one's votes again. And Ann marks A-2 as the answer that fixed her loop, though A-4 has more votes.

## Step 8: Let the asker accept one answer {#accept}

Ann accepts A-2, which scores 1, below A-4's 2. Bo tries to accept it too, and later Ann changes her mind to A-1. Sorting by score alone can't put A-2 first.

> Think first: Best first, Ann's Q-1 lists A-4, A-1, A-2. Bo accepts A-2. Then Ann accepts A-2, A-2 again, and A-1. What does each accept say, and what is the best-first list at the end?

A question gets one more field, accepted, which holds one answer or nothing. With one field, a new accept replaces the old one by itself.

{{code: Question}}

Forum.accept refuses a missing post, anything that isn't an answer, and an empty user. Then it finds the answer's own question through its parent. It refuses anyone but that question's author, and the answer already accepted.

{{code: Forum.accept}}

Ranking takes the accepted answer out, sorts the rest as before, and puts it first. The question's list of answers never changes.

{{code: Ranking.rank}}

QaSite.accept and QaSite.rankedAnswers pass the calls on.

{{figure: accepted}}

{{fig:accepted}} runs six accepts, with two more of Ann's: Q-1 itself and A-3. Bo isn't Q-1's author, Q-1 is no answer, and A-3 answers Bo's Q-2, so the first three are false.

Ann's accept of A-2 is true, and the list is [A-2, A-4, A-1]. A second accept of A-2 is false. A-1 is true, and the list is [A-1, A-4, A-2]. answers(Q-1) says [A-1, A-2, A-4] throughout.

An accepted answer leads even when it scores lowest. That is the rule we were given.

Three slips, each against the 35 tests before comments:

- A flag on each accepted answer leaves two flags after Ann's change. Putting flagged answers first, in the order accepted, gives [A-2, A-1, A-4]: 1 fails.
- Moving the accepted answer to the front of the question's list makes answers(Q-1) say [A-2, A-1, A-4]. No test catches it, but a case in the practice list does.
- Refusing an asker's own answer adds a rule we weren't given. No test catches it. In a practice case, Ann answers her own question, and her accept wrongly says false.

{{figure: map@accept}}

Forum.accept holds five checks, and their order matters. A question's parent is the empty string, so looking up its parent finds nothing. We check it is an answer first. Next, Eve wants to ask Bo which call he means, without posting an answer.

## Step 9: Add comments as one more kind of post {#comments}

Later in the round, users want to comment on questions and answers, and vote on the comments too. A comment may not take comments of its own. Eve asks on A-1 "Which call?".

> Think first: A-1 scores 1. Eve comments on A-1, Fay replies to Eve's comment, and Bo votes Eve's comment up. Which classes change, and what does A-1 score now?

A comment is a post with kind "comment" and a parent, a question or an answer. Every post gets a list of its comments, so Post is finished:

{{code: Post}}

The forum makes a comment the way it makes an answer. It finds the parent among all posts, and refuses a missing one or a comment. It checks the author and the text, then numbers the comment with its own letter, C.

{{code: Forum.comment}}

{{code: Forum.commentsOf}}

QaSite.postComment and QaSite.comments pass the calls on.

Nothing else changes. Votes takes C-1 as one more id. Forum.vote finds C-1 among the posts like any other, and makes the same four checks. Forum.accept already refuses anything that isn't an answer, and Ranking reads only a question's answers.

{{figure: thread}}

{{fig:thread}} lands three comments, with one more from Fay, on Q-1. Eve's is C-1. Fay's reply to C-1 is refused and uses no number, and her comment on Q-1 is C-2. Bo's vote on C-1 is true, and Eve's, on her own comment, false.

score(C-1) is 1, and score(A-1) is still 1. comments(A-1) is [C-1], comments(Q-1) is [C-2], and comments(C-1) is []. answers and ranked_answers show no comment.

{{figure: twist-comments}}

{{fig:twist-comments}} sorts the classes. The voting code and the ranking code already worked, and neither changed. That is the **open-closed principle**: new behaviour comes in as new code, without changing code that already works. Post and Forum did change. Votes and Ranking did not, and they hold the hardest rules.

Four wrong versions, each run against all 45 tests:

- A Comment class with its own votes would work, but the one-vote rule is copied, and the two copies can drift apart.
- Putting a question's comments in its list of answers, marked by kind, makes answers(Q-1) list C-2: 1 fails.
- Letting a comment take comments makes Fay's reply C-2: 1 fails.
- If accept only refused questions, then once comments exist a comment on a question could be accepted. Accept must test "is an answer". No test catches it, but a case in the practice list does.

{{figure: map@comments}}

Every post carries a list of comments, even a comment, whose list stays empty. The tests ask no more.

## The final design {#final}

{{figure: map}}

Read the class diagram from the top. QaSite passes every call to Forum. Forum owns every post, a second map of the questions, the id counters, Votes and Ranking, and makes every check.

A Question is a Post with its answers and the accepted one. Votes knows only ids and users, and Ranking reads scores from Votes.

A sequence diagram puts each class in a column and draws each call as an arrow between them, in order from the top.

{{figure: one-vote}}

{{fig:one-vote}} follows Eve's up vote on A-4 through every class. Later, ranked_answers(Q-1) asks Ranking, which reads each answer's score from Votes and sorts.

The code has no lock, thread, clock, disk or randomness. Everything lives in memory, so a restart loses every post and every vote. A database version would save the posts, the counters, each accepted answer and the votes.

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule: nextId and askQuestion, answer, cast, vote, accept and rank. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: ids, refusals, the vote rules, what's left out |
| 9 | Steps 1 to 3: the post, the ids, a question's answers |
| 12 | Steps 4 to 6: the votes, the checks, taking one back |
| 10 | Steps 7 and 8: the sort and the accepted answer |
| 5 | Step 9: comments |
| 4 | Two votes at once, or reputation |

Say early that a score is never stored. Trace Dee's switch and Ann's change of mind aloud. If time runs short, speak the comments.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one post and let each user of the morning break the design.

1. The prompt's nouns: a user is a name, one Post holds questions and answers, and a Forum sits behind a thin QaSite.
2. Ann's empty title: check first, then number, with one counter per letter.
3. Cy's answer to an answer: Question extends Post and keeps its answers, and a second map finds questions.
4. Cy's second vote and Dee's switch: keep the votes, and sum them for the score.
5. Votes on your own post: the forum checks, and Votes keeps one rule.
6. Dee's take-back: remove the entry, and the sum follows.
7. The tie: sort a copy when asked, and the sort keeps posting order.
8. Ann's accept: one field on the question, put first by Ranking.
9. Eve's comment: one more kind of post, and Votes doesn't change.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change and the ones that don't, before any detail.

### Two votes at the same moment {#two-voters}

"Two people vote on the same post at the same moment. What could go wrong?"

A thread is one line of work that runs alongside others. A lock lets one thread in at a time; a second call that wants it waits. The tests make one call at a time, so the code has no lock.

With two threads, Bo's double click on Ann's Q-1 can run twice at once. cast is a check, then a write. Both calls check, both find no vote, both write up, and both say true.

{{figure: race}}

The score is still 1, since one entry holds one vote, but Bo was told true twice. Two posts at once are worse: both can read the same counter, and both become Q-3.

The fix is one lock on Forum, taken by every public method, reads included. A lock in Votes alone would miss the counters, and a ranked list could be read halfway through a switch. No public Forum method calls another, so no thread ever asks for the lock it already holds. In Java, synchronized on a method takes the object's lock for the whole call.

```java
synchronized boolean unvote(String user, String postId) {
    return votes.retract(user, postId);
}
```

```python
def unvote(self, user, post_id):
    with self.lock:
        return self.votes.retract(user, post_id)
```

In Python the lock is a threading.Lock made in the constructor, the method that builds a new Forum. Every other public method is written the same way.

{{figure: two-clicks}}

The second click waits, finds Bo's up already there, and gets false like any repeat.

### Reputation from votes {#reputation}

"Users should earn reputation when others vote up their posts. Where does that go?"

{{figure: twist-reputation}}

Reputation can be worked out when asked: the sum of the scores of every post the user wrote. Forum gains reputation(user), and QaSite one call to pass it on. Votes doesn't change, and a side run passes all 45 tests.

After the morning, Dee has 2: A-4 scores 2 and A-3 scores 0. Bo has 1 from A-1, as Q-2 scores 0. Cy has 1 from A-2, Eve 1 from C-1, and Ann and Fay 0.

Ask first whether comment votes count, and what a down vote costs. A stored total reads faster, but must move on every cast and unvote.

### Deleting an answer {#delete-answer}

"Authors can delete their own answers. What happens to the votes and the comments?"

{{figure: twist-delete}}

delete(user, answer) works only for the answer's author, and only on an answer. It takes the answer out of its question's list, and clears accepted if it was that one. It drops the answer and its comments from the posts. Votes needs a new method, forget, to drop their votes.

A side run passes all 45. After the morning, Dee deletes A-4: ranked_answers(Q-1) is [A-1, A-2], score(A-4) is 0, and the next answer is A-5, since a counter never goes back. Without forget, score(A-4) still says 2.

### Tags on questions {#tags}

"Questions get tags, and people can list the questions with a tag. How would you add that?"

{{figure: twist-tags}}

post_question takes a list of tags. The forum keeps an index, a map from a tag to its questions in posting order, filled where a question is made. A repeated tag or an empty one is dropped.

A side run passes all 45. After the morning, Gus asks Q-3 tagged python, performance and python again, and Hal asks Q-4 tagged python. questions_tagged(python) is [Q-3, Q-4]. Java has no default arguments, so it needs a second postQuestion.

### What each call costs {#costs}

Posting, accepting and each vote are a few lookups in a map. A score walks every vote on the post. A ranked list sorts the answers and sums each one's votes on every call.

Python's sort key, the value it sorts by, is worked out once an answer. Java's comparator, which compares two answers, sums both on every comparison.

Say a question has a few dozen answers, each with a few dozen votes. That is thousands of additions a call, too few to matter. With thousands of answers, keep a running total for each id in Votes, moved by the new value less the old in cast and retract. A side run of that changes no answer.

Votes keeps an empty map for every id ever voted on. Java's score is an int, which would overflow and turn negative past about two billion votes on one post; Python's doesn't.

### In a machine coding round {#coding-round}

You have about two hours, and code that has to run. One file for each class: Post and Question, Votes, Ranking, Forum and QaSite.

{{timeplan}}

Build posts and ids first, then Votes and the forum's checks, then ranking and accept, and comments last. Keep time to run Ann's morning. The reviewer will ask what a new kind of post touches, and why there is no score field.

### In an implementation round {#stage-by-stage}

**Posting** is steps 1 to 3: watch a refused post using a number, and an answer to an answer. **Voting** is steps 4 to 6: a second vote, own posts, and unvote twice. **Best answers first** is steps 7 and 8: ties, and an accepted answer below the rest. **Comments** is step 9: a comment on a comment.

Only the empty string is refused, so a title of one space counts, in both languages. Java throws on a null string; the tests never send one.

Some slips pass every test: ties by id as text, accept moving the list, refusing your own answer, and accepting a comment.
