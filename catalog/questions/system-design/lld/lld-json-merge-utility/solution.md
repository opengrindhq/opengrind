## The question {#question}

Nora runs the settings for a shop app. Her platform team keeps one document of settings, called defaults. Jonas, in the Berlin office, keeps his own, called berlin, with only what Berlin does differently. The app reads live: the two merged into one, with Berlin's values on top. Design the classes of a small library that builds live.

A JSON document is a set of keys, each with a value: `{"port":8080,"title":"Shop"}` gives the key port the value 8080. JSON calls such a set an object, written Obj in code. A value can be an object too, so a document is a small tree. A place in it is written as keys joined by dots: db.host is host inside db.

{{figure: two-docs}}

{{fig:two-docs}} shows both documents, a place a row. Look at db: each side holds part of it, and live needs both.

One problem to keep in mind. defaults has db with host main and pool 5; berlin has db with pool 20 and user berlin. live must have host main, pool 20 and user berlin. And after Nora changes live, defaults must still say pool 5. Steps 5 and 6 answer it.

Your code is checked by a fixed set of tests. They call one class, JsonMerger, one call at a time, and compare each answer.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What does a merge give back, and can the inputs change? | A new document under the target's name. The inputs stay as they were, unless the target is one of their names: then that one is replaced. |
| Who wins when both sides have a key? | Two objects are merged key by key, going down. Anything else, the update wins, whatever its type. Null is a value, and a list replaces a list whole. |
| In what order do keys come out? | The order they were first added; replacing a value keeps its place. A merge keeps the base's keys in order, then the keys only the update has. |
| Do I read JSON text or files? | No. A document is built in the library with put and push, a value at a time. |
| What can a value be? | null, true, false, a whole number, or a text in double quotes with no quote or backslash inside. A list holds single values only, and a path never goes into one. |
| How is a place named? | Keys joined by dots, like db.host: a path. put makes missing objects on the way, and a path through a value is refused. |
| Can a caller choose how two values combine? | Overwrite, append or keep, for one exact path, or for every path when the path is empty; the default starts as overwrite. A rule counts only where both sides have the key. |
| Will calls come at once, and how deep? | One call at a time. The tests go ten levels deep; the reference survives a few hundred. Be ready to say what breaks with many callers or thousands of levels. |

A level is one step down into an object: host sits one level below the top of defaults. The base is the first document a merge takes, the update the second, and the result is what it builds.

These are the calls the tests make, written the Python way; Java spells them newDoc and setRule. Each is built in the step that needs it.

| Call | Takes | Returns; when refused |
|---|---|---|
| new_doc | a name | true; false for an empty or taken name |
| put; push | a document, a path, a value written as JSON | true; false, and nothing changes |
| show | a document | its compact JSON; the empty string |
| merge | a base, an update, a target name | true; false for a missing input or an empty target |
| set_rule | a path, a mode: the name of a way to combine (overwrite, append, keep) | true; false for a bad path or mode |

Done well, nothing throws, even a few hundred levels down; a refused call changes nothing. A new way of combining two values is one new class and one more name in the rules, and a rule that returns a value needs no change to the walk.

The reference is our working solution, which we ran to get every value. Side run: we ran a changed copy of the code, and say what changed. Code is shown in Python and Java. Value and MergeRule are Java interfaces (step 4 says what one is); steps 4 and 7 say what stands in for them in Python. The reference has no lock, no parser and no files.

Not now: fractions, escapes, lists of objects, removing anything, rules a caller writes, many callers and very deep documents. Go deeper says where each goes.

## Step 1: Keep each document under its name {#named-docs}

Nora makes a document called defaults and puts port 80, then title Shop, then port 8080. show must write `{"port":8080,"title":"Shop"}`, with port still first, and a second document called defaults must be refused.

> Know first: A class, such as Workspace, has its own data, its fields, and its own actions, its methods; each one made from it is an instance. A map is a lookup from a key to a value, such as from a name to the document with it. A class diagram draws each class as a box, with lines for which class holds which.

> Think first: Nora puts port 80, title Shop, then port 8080. In what order does show write the two keys, and what decides it?

A Workspace keeps every document in a map, from its name to the document. A document is an object, an Obj, with its own map from key to value. That map keeps keys in the order they were first added.

So writing a key again changes its value and leaves the key in place, and show needs no sorting. Java's map is a LinkedHashMap; Python's dict keeps that order already.

{{code: Workspace.create}}

{{code: Workspace.show}}

show asks the document to write itself with render, built in step 4. A single value, such as 8080 or "Shop", is a Scalar, which keeps the JSON text it was given. put finds the document and sets the key; its code waits for step 3.

{{figure: first-put}}

{{fig:first-put}} follows the third put. Look at the fourth message: port is there already, so only its value changes.

The tests call JsonMerger, and it passes every call on. That's the **Facade pattern**: a small class in front that passes calls on, so the classes behind it can change.

{{code: JsonMerger.newDoc}}

{{code: JsonMerger.put}}

| Option | Verdict |
|---|---|
| Keep each document as JSON text, and edit the text on each put | Breaks: every put must find its key inside a string, and a merge would have to read the text back into values |
| A map from name to Obj, each Obj a map that keeps the order of adding | Our pick |

So far: new_doc defaults answers true, and again false; the empty name, false. show defaults writes `{"port":8080,"title":"Shop"}`. show nowhere gives the empty string, and put on nowhere answers false.

This is the class diagram. It grows with each step.

{{figure: map@named-docs}}

The cost: a plain Java HashMap would keep an order of its own, so the map's kind matters. Next, a teammate types put port 08080, and nothing checks that a value is one.

## Step 2: Check a value's text before it goes in {#literals}

Nora puts owner "ops" and cache false. A teammate tries port 08080, then 1.5, then ops without quotes. Each must be refused, and defaults must not change.

> Think first: Which of 0, 01, -0, -1 and "" are values, and which part of the code decides?

A value arrives as text, a JSON literal: the way it is written in a JSON file. Scalar.parse says whether the text is one, and gives back the Scalar or nothing.

{{code: Scalar.parse}}

null, true and false must match exactly. A whole number has an optional minus and no leading zero, so 0 is fine and 01 and -0 are not. A text sits in double quotes with no quote or backslash inside. Python calls the two checks `_is_integer` and `_is_text`.

{{code: Scalar.isInteger}}

{{code: Scalar.isText}}

The text is checked once, on the way in, so the Scalar keeps it as given and show writes it back unchanged. The check comes before any change, so a refused put has nothing to undo.

{{figure: literal-rows}}

{{fig:literal-rows}} takes ten of the texts tried. Look at the fourth and fifth rows: 08080 and -0 read as numbers to a person, and are refused.

So far: owner "ops" and cache false go in. 08080, -0, 1.5, +1, tru, True, "open, "a"b", a backslash inside quotes, nothing at all (not even quotes), a lone minus and ops answer false. show writes `{"port":8080,"title":"Shop","owner":"ops","cache":false}`. In a side run, null, -1, 0, "", "Nora's shop" and 5000000000 all went in and came out as given.

| Option | Verdict |
|---|---|
| Store the text as it comes, and check it in show | Breaks: put has already answered true, and defaults holds a value show can't write |
| Turn the text into a number or a string of the language | Works at a cost: show must write each kind back, and 5000000000 and "" must come out exactly as given |
| Check the text once and keep it as given | Our pick |

In the diagram, Scalar now checks its text.

{{figure: map@literals}}

The cost: real JSON with fractions or escapes is refused; the check is the one place to add them. Next, Nora wants the database's host under db, and a key so far is one word.

## Step 3: Walk a dotted path, making objects on the way {#dotted-paths}

Nora puts db.host "main" and db.pool 5, and there is no db yet. A teammate tries port.x and title.en.x, which run into a value. Those must be refused, and nothing may be left half made.

> Think first: Nora puts title.en.x where title holds "Shop". Which check refuses it, and what has been made by then?

PathText.split cuts a path at its dots into keys. It refuses an empty key, or one with a quote or a backslash, so the empty path, db..pool, .db and db. are all refused.

{{code: PathText.split}}

Obj.walk goes down every key but the last. Where a key is missing it makes an empty object; where a key holds anything that isn't an object, it stops and gives back nothing.

{{code: Obj.walk}}

Workspace.put checks the document, the path and the value first. Then it walks, and sets the last key.

{{code: Workspace.put}}

The walk can meet a value only before it has made anything: once it makes an object, every key below is missing too. So a refusal leaves nothing behind, one call at a time.

{{figure: db-host-put}}

{{fig:db-host-put}} runs two puts. Look at the second strip: title holds "Shop", so the walk stops there, and en is never made.

So far: db.host "main" and db.pool 5 go in, and show ends `"db":{"host":"main","pool":5}}`. port.x, owner.name, title.en.x, db..pool, .db, db., the empty path and a key with a double quote answer false.

| Option | Verdict |
|---|---|
| Store the dotted path itself as one key | Breaks: show would write "db.host" at the top, and db.host and db.pool would share no db |
| Check everything that can fail, then walk and set | Our pick |

The diagram adds PathText, and Obj gains walk.

{{figure: map@dotted-paths}}

The cost: a key can never hold a dot, since the dot is the separator. Next, Nora wants a list of tags, web and eu, and put sets one value.

## Step 4: Let lists and objects write themselves the same way {#lists}

Nora pushes tags web, then eu, and db.tags ssd, where no list exists yet. A push where a value or an object already sits must be refused. show must write the lists inside the document.

> Think first: show is called on defaults. Who writes `"tags":["web","eu"]`, and which class knows it is a list?

An Arr is a list, the API's array: it holds single values, in order, in one field, items. push makes one where nothing is, adds to its end, and refuses a place that holds an object or a value.

{{code: Workspace.push}}

A path never goes into a list, so the walk refuses tags.x. Now there are three kinds of value, and two hold others. Each answers the same request, write yourself: a Scalar gives its text, and an Obj or an Arr asks each value inside, and joins the answers.

{{code: Obj.render}}

{{code: Arr.render}}

In Java the request is an interface, Value: a list of methods a class must have. Obj, Arr and Scalar each implement it. Its second method, copy, comes in step 5.

```java
interface Value {
    String render();
}
```

```python
"""No class: any instance with a render() method is a value, as Obj, Arr and Scalar are."""
```

So show is one call on the top object. That's the **Composite pattern**: one way to ask a single value and a value made of others.

{{figure: defaults-tree}}

{{fig:defaults-tree}} draws defaults as a tree. Look at the two lists, one under the top and one under db: each writes its own brackets, and only Arr knows it is a list.

So far: tags "web" and "eu" and db.tags "ssd" go in. push port 1, push db 1 and push tags 08 answer false. show writes `{"port":8080,"title":"Shop","owner":"ops","cache":false,"db":{"host":"main","pool":5,"tags":["ssd"]},"tags":["web","eu"]}`. In a side run, put tags 5 replaced the whole list.

| Option | Verdict |
|---|---|
| One show method that asks what kind each value is | Works at a cost: every new kind edits it, and the copy coming with the merge would need the same checks again |
| Each kind of value writes itself | Our pick |

The diagram adds Value and Arr.

{{figure: map@lists}}

The cost: a list can't hold an object, as we were asked. The documents stage is done. Now Jonas builds berlin, and the app needs one document from the two.

## Step 5: Build the result on a deep copy of the base {#copy-first}

The first merge we try writes berlin's keys straight into defaults. show defaults then says port 9090, and the next merge starts from Berlin's values.

So far: defaults as at the end of step 4. Jonas makes berlin, puts port 9090, owner null, cache.mb 64, db.pool 20 and db.user "berlin", pushes db.tags "nvme" and tags "de", then puts debug true. show berlin writes `{"port":9090,"owner":null,"cache":{"mb":64},"db":{"pool":20,"user":"berlin","tags":["nvme"]},"tags":["de"],"debug":true}`.

> Think first: After a merge Nora pushes x onto live's tags. If live started as a copy of defaults' top level only, sharing what sits below, which documents change?

A Merger builds the result. It starts from a copy of the base, then walks the update's keys: a key the base lacks is added, and a key both have takes the update's value. For now the walk is this loop, written for the page:

```java
Obj merge(Obj base, Obj update) {
    Obj result = base.copy();
    for (Map.Entry<String, Value> e : update.fields.entrySet()) {
        result.fields.put(e.getKey(), e.getValue().copy());
    }
    return result;
}
```

```python
def merge(self, base, update):
    result = base.copy()
    for key, theirs in update.fields.items():
        result.fields[key] = theirs.copy()
    return result
```

The copy must be a **deep copy**: a copy of every object and list all the way down, sharing nothing that can change. Each value copies itself, as it writes itself, so Value gains copy.

{{code: Obj.copy}}

{{code: Arr.copy}}

A Scalar gives itself back: it never changes once made, so sharing one can't be seen.

{{code: Scalar.copy}}

Workspace.merge refuses a missing document or an empty target, and stores the result under the target's name at the end. JsonMerger hands it the one Merger.

{{code: Workspace.merge}}

{{figure: three-starts}}

{{fig:three-starts}} sets three side runs side by side. Look at the middle row: live and berlin share one tags list, so the push reaches berlin.

With the copy all the way down, live is `{"port":9090,"title":"Shop","owner":null,"cache":{"mb":64},"db":{"pool":20,"user":"berlin","tags":["nvme"]},"tags":["de"],"debug":true}`: the base's keys first, then debug. A put into live changes neither input. A missing update, or the empty target, answers false.

| Option | Verdict |
|---|---|
| Write the update into the base itself | Breaks: defaults ends with port 9090 and owner null |
| Copy the base's top level only | Breaks: live and berlin share their tags list, so a push to live changes berlin |
| Copy the base all the way down, and each value taken from the update | Our pick |

The diagram adds Merger, and every value gains copy.

{{figure: map@copy-first}}

The cost: every merge copies the whole base, even keys the update never touches. And live's db is berlin's db whole: host main is gone, though only defaults has it.

## Step 6: Merge two objects one level down {#go-down}

defaults has db with host main and pool 5; berlin has db with pool 20 and user berlin. live must keep host main, take pool 20 and add user berlin, not replace the whole db.

> Think first: defaults has owner "ops" and cache false; berlin has owner null and cache {"mb":64}. With the walk below, what does live hold at each?

When both values at a key are objects, the walk merges those two the same way it merges the top. Any other pair, the update's value wins. Inside the loop, the line that put the update's copy becomes this, still written for the page:

```java
Value mine = result.fields.get(e.getKey());
if (mine instanceof Obj && e.getValue() instanceof Obj) {
    result.fields.put(e.getKey(), merge((Obj) mine, (Obj) e.getValue()));
} else {
    result.fields.put(e.getKey(), e.getValue().copy());
}
```

```python
mine = result.fields.get(key)
if isinstance(mine, Obj) and isinstance(theirs, Obj):
    result.fields[key] = self.merge(mine, theirs)
else:
    result.fields[key] = theirs.copy()
```

So merge calls itself, one level down. That's **recursion**: a method that solves a case by calling itself on a smaller part.

{{figure: two-dbs}}

{{fig:two-dbs}} builds live's db a key at a time. Look at host and user: host comes from the copy of defaults' db, and user, which only berlin has, is added last.

Null and a clash of types need nothing new. owner "ops" meets null, and null wins. cache false meets an object, which isn't two objects, so berlin's object wins.

So far: merge defaults berlin live answers true. live is `{"port":9090,"title":"Shop","owner":null,"cache":{"mb":64},"db":{"host":"main","pool":20,"tags":["nvme"],"user":"berlin"},"tags":["de"],"debug":true}`. put live db.host "replica" and push live tags "x" leave both inputs unchanged. Merging again into live gives the identical document.

The inputs stay as they were only when the target is a third name. Side runs: berlin merged with itself into twin gives berlin. merge defaults berlin defaults answers true and replaces defaults, as we were told it may; berlin is unchanged.

| Option | Verdict |
|---|---|
| Take the update's value whole, as before | Breaks: live loses host main, which only defaults has |
| Treat null in the update as missing, and keep the base | Breaks: null is a value like any other, and live must hold null at owner |
| Merge two objects one level down, and let the update win anything else | Our pick |

In the diagram, the Merger now goes one level down.

{{figure: map@go-down}}

The cost: each object found on both sides is copied with the base, and again when the walk goes in. Each level holds one more call open, waiting for the one below to finish; Go deeper says where that stops. The merge stage is done, and Nora wants tags joined and owner kept as "ops".

## Step 7: Take the choice for a pair out of the walk {#pair-rule}

The walk's one line decides every pair the same way. Joining two lists and keeping the base's value are two more ways, each wanted at a path of its own. Where does that choice live, so that a new way doesn't edit the walk?

> Think first: The walk meets debug, which only berlin has. Should it ask anyone how to combine debug, and why?

A pair is the two values at one key found on both sides. The walk does two jobs: visiting keys, which never changes, and deciding a pair, which keeps growing. We split them.

A rule is a class with one method, combine, that takes the pair and gives back one value. Each way is a rule; its name is its mode. In Java a rule is the MergeRule interface. Python needs no class: any instance with that method will do.

```java
interface MergeRule {
    Value combine(Value base, Value update, Merger merger, String path);
}
```

```python
"""No class: any instance with a combine(base, update, merger, path) method is a rule."""
```

Overwrite is the first rule, and step 6's line has moved into it. Two objects go back to the Merger to merge one level down; anything else, the update's copy wins.

{{code: Overwrite}}

Rules is a small class that holds the rules and finds the one for a path. The walk is now mergeObjects. It builds each key's full path, like db.pool, with PathText.join, and asks Rules for that path's rule. A key only one side has is copied, and no rule is asked. merge starts the walk at the top, with the empty path.

{{code: PathText.join}}

{{code: Merger.mergeObjects}}

{{code: Merger.merge}}

For now Rules holds one rule, the default (called fallback in code), Overwrite, used for any path with no entry of its own. That's the **Strategy pattern**: the part that decides is handed in, and can be swapped without touching the code that uses it.

{{figure: walk-and-ask}}

{{fig:walk-and-ask}} follows berlin's keys in the walk's order. Look at db.user and debug: only berlin has them, so they are copied without asking.

So far: no rules set, and merge gives the same live as step 6. We printed every path the walk asks about: port, owner, cache, db, db.pool, db.tags and tags, in that order, and Overwrite answered each. title is never visited, since only defaults has it.

| Option | Verdict |
|---|---|
| An if on the path inside the walk: if the path is tags, join | Works at a cost: every new choice edits the walk, and Nora's paths would live in the library's code |
| A flag on merge: overwrite or append for the whole merge | Breaks: one choice per merge, and Nora wants tags joined and owner kept in the same merge |
| A one-method rule, found by the key's path | Our pick |

The diagram adds MergeRule, Rules and Overwrite, and Merger gains mergeObjects.

{{figure: map@pair-rule}}

The cost: a call through a rule for each pair, and a path built for each key. And nothing yet names a path, so berlin's null still wipes owner.

## Step 8: Keep the base value at one exact path {#keep-one-path}

berlin's owner is null, and live's owner must stay "ops". Nora wants a rule for owner only: every other key must still take the update's value.

> Think first: Nora sets keep at db. berlin's db has user berlin, a key defaults' db lacks. Is user in live?

Keep is the second rule. It gives back the base's value whole and takes nothing from the update, even when both are objects. The result already started as a copy of the base, so returning it shares nothing.

{{code: Keep}}

Rules keeps a map, byPath, from a path written in full from the top to its rule. set_rule owner keep stores Keep under owner, and the walk's lookup by the key's full path finds it. Any path with no entry still gets the default.

{{code: Rules.ruleFor}}

The match is exact: a rule for pool is not a rule for db.pool. set finds the rule by its mode, a lower-case name, so far overwrite or keep; a bad mode or path answers false. Step 10 shows its code.

{{figure: owner-two-ways}}

{{fig:owner-two-ways}} merges the two owners twice. Look at live in the second strip: with keep at owner, "ops" stays.

So far: set_rule owner keep answers true. Keep with a capital, merge, the empty mode and the path own..er answer false. merge gives live owner "ops", the rest as before. Side runs on fresh copies: keep at db gives db `{"host":"main","pool":5,"tags":["ssd"]}`, with no user, and keep at pool leaves db.pool at 20.

| Option | Verdict |
|---|---|
| Match a rule to every path that ends with its key | Breaks: a rule for tags would also reach db.tags, a place Nora never named |
| Match a rule to its path and everything below it | Works at a cost: a rule at db would reach db.pool and db.tags too, and a second rule at db.pool needs one more rule to say which wins |
| A map from the exact full path to its rule | Our pick |

The diagram adds Keep, and Rules now finds a rule by path.

{{figure: map@keep-one-path}}

The cost: Nora must name every place in full. Keep gives back one side whole, and nothing yet makes one list out of two.

## Step 9: Join two lists, and hand the rest on {#append-lists}

Nora wants tags joined, base first: ["web","eu","de"]. If append meets two numbers or two objects at a path, it must act as overwrite does, without a second copy of Overwrite's code.

> Think first: Append is set at port, where both sides hold a number. What comes out, and which class decides?

Append joins two lists: a copy of the base's items, then copies of the update's, repeats kept. For any other pair it hands the call to the rule it holds, so two objects are still merged and anything else still takes the update's value.

{{code: Append}}

That's the **Decorator pattern**: an instance that wraps another of the same kind, adds one case, and passes the rest on. The Rules constructor builds the rules once and names each in a map, modes, with Append built around the same Overwrite.

{{code: Rules.Rules}}

So a new rule that gives back a value is one new class and one more line in that map.

{{figure: pairs-grid}}

{{fig:pairs-grid}} combines three of Nora's pairs with each rule. Look at the Append column: only the lists are joined, and the number and the objects come out as under Overwrite.

So far: owner keep. set_rule tags append, and a merge gives tags ["web","eu","de"], with db.tags still ["nvme"]. set_rule db.tags append, and db.tags is ["ssd","nvme"].

Side runs on fresh copies: append at port, db, cache and owner gave the same as no rule. With berlin's tags as ["de","eu"], append gave ["web","eu","de","eu"].

| Option | Verdict |
|---|---|
| Copy Overwrite's two branches into Append | Works at a cost: the same rule lives in two classes, and a fix to one is missed in the other |
| Let Append extend Overwrite | Works at a cost: it extends one rule only; holding a rule lets any rule sit underneath, though today only Overwrite does |
| Join the lists, leaving out repeats | Breaks: repeats are kept, so berlin's ["de","eu"] must give ["web","eu","de","eu"] |
| Append holds another rule and hands it every pair that isn't two lists | Our pick |

The diagram adds Append, and Rules names its modes.

{{figure: map@append-lists}}

The cost: Append can't stand alone; it needs a rule to hand on to, chosen once, when Rules is built. And Nora's team owns every value Berlin hasn't been allowed to change: naming each path is a long list.

## Step 10: Set a default for every other path {#default-rule}

Nora tries the empty path with keep: every key without its own rule keeps the base. Her rules for owner, tags and db.tags must still hold, and the live she merged earlier must not change.

> Think first: The default is keep and db.tags has append. What are db.tags in the new merge, and why?

So far: owner keep, tags append, db.tags append. live is `{"port":9090,"title":"Shop","owner":"ops","cache":{"mb":64},"db":{"host":"main","pool":20,"tags":["ssd","nvme"],"user":"berlin"},"tags":["web","eu","de"],"debug":true}`.

The default is the rule for any path with no entry. It starts as Overwrite, and set_rule with the empty path replaces it. Setting a path again replaces its rule.

{{code: Rules.set}}

A merge reads the rules while it runs. So a document already merged never changes when a rule does, one call at a time. The top of a document is always merged key by key, since the empty path names the default. A key only one side has still never asks, so berlin's debug is added even under keep.

{{figure: rule-lookup}}

{{fig:rule-lookup}} looks up five paths with keep as the default. Look at the last row: db gets Keep from the default, so the walk never goes into db and never asks at db.tags.

So far: the empty path with keep answers true, and a merge into kept gives `{"port":8080,"title":"Shop","owner":"ops","cache":false,"db":{"host":"main","pool":5,"tags":["ssd"]},"tags":["web","eu","de"],"debug":true}`. It asks five times: at port, owner, cache, db and tags. title and debug are on one side only, and db is kept, so nothing below it is asked. live is unchanged.

Append holds the Overwrite built with Rules, not the current default: in a side run with the default keep and append set at port, port is 9090. And a rule reaches only later merges: merge into before, set tags append, merge into after, and only after has ["web","eu","de"].

| Option | Verdict |
|---|---|
| A rule for the empty path, kept in the map like the others | Breaks: no key's path is empty, so the walk would never find it |
| Let Append hand on to the default, not to Overwrite | Breaks: append must act as overwrite on anything else, so port must be 9090 |
| One default beside the map, used when the map has no entry | Our pick |

In the diagram, Rules now looks up the path, else the default.

{{figure: map@default-rule}}

The cost: a kept object is never walked, so a rule below it is never asked. The three stages are done; the twists are in Go deeper.

## The final design {#final}

{{figure: map}}

This is the class diagram, whole. Read it from the top. JsonMerger passes calls on. The Workspace keeps documents by name and is the only code that changes one. Every value writes and copies itself. The Merger walks the update's keys over a copy of the base, and for each pair asks Rules for a rule by exact path.

{{figure: live-merge}}

{{fig:live-merge}} follows the app's merge with Nora's three rules set. Look at messages 3 to 6: seven pairs reach a rule, and title, debug and db.user never do.

For a result of 3 objects and 2 lists, this merge copied an object 4 times and a list 5 times:

| Copy | Objects | Lists |
|---|---|---|
| The base, all the way down | the top, db | tags, db.tags |
| berlin's cache, which wins over false | cache | |
| db again, as the walk goes in | db | db.tags |
| The base's lists, in Append | | tags, db.tags |

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: values, paths, what a merge gives back, and who wins |
| 10 | Steps 1 to 4: documents by name, checked values, paths, lists |
| 10 | Steps 5 and 6: a copy of the base, and objects merged one level down |
| 15 | Steps 7 to 10: a rule for each pair, keep, append, the default |
| 5 | A change from Go deeper: many callers, a deep document, or a caller's rule |

Write Workspace.put, Merger.mergeObjects and Append in full. If time runs short, trace Nora's db through the merge.

What each level should show:

{{levels}}

## Recap {#recap}

Each thing Nora asked for broke the design once.

1. A replaced port: one map that keeps the order of adding.
2. 08080: a value checked once, on the way in.
3. db.host: check everything, then walk and set.
4. tags: values that write themselves.
5. A merge that changed defaults: a copy all the way down.
6. host main lost: two objects merged one level down.
7. Two more ways to combine: a rule for each pair.
8. owner "ops": Keep, found by exact path.
9. tags joined: Append, which hands the rest on.
10. Every other path: a default beside the map.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Many callers at once {#two-callers}

"Many services call it at once, sharing rules and documents. What makes that safe?"

The tests make one call at a time, so the reference has no lock, and a merge leaves its inputs alone only then. It changes no input, but reads maps that other calls change.

{{figure: two-callers}}

{{fig:two-callers}} is a side run in Python: a put into berlin made from inside a merge, while the walk was on berlin's keys. Python raised RuntimeError, and no live was stored; Java throws ConcurrentModificationException there. A second side run set the default to keep after port: live took port 9090, then the base for every later key.

The fix is a read-write lock on the Workspace. A lock lets one caller at a time in; a read-write lock lets many readers in at once, or one writer alone. A merge builds under the read lock, lets it go, then takes the write lock to store. Trading one for the other while held deadlocks, each caller waiting on the other for ever: two merges would each hold a read lock and wait for the write lock.

```java
Obj made;
lock.readLock().lock();
try {
    made = merger.merge(docs.get(base), docs.get(update));
} finally {
    lock.readLock().unlock();
}
lock.writeLock().lock();
try {
    docs.put(target, made);
} finally {
    lock.writeLock().unlock();
}
```

```python
with self.lock:
    self.docs[target] = merger.merge(self.docs[base], self.docs[update])
```

The checks for a missing document stay first, under the read lock. Python's standard library has a plain Lock only, so every call takes it. For the rules, set builds a new byPath and default and swaps both in as one object, which a merge reads once, at its start.

### A document thousands of levels deep {#very-deep}

"Documents can be thousands of levels deep. What breaks, and what do you do?"

put survives any depth, since walk is a loop. show, copy and merge call themselves, a level a call. Python lets {{py_call_limit}} stay open by default. A side run on a chain of keys k.k.k, built with put, wrote a chain {{py_show_depth}} deep and failed one level deeper; merge failed at about the same depth.

{{figure: deep-chain}}

Java's show went some thousands of levels on the machine that ran it; its merge ran out of memory at {{java_merge_heap}}, as the next deep dive says. Either refuse a path past a stated depth with false, in put and PathText, or keep a list of pairs still to do in place of open calls, in Merger, copy and render, as {{fig:deep-chain}} shows.

### Copying the base more than once {#copy-cost}

The walk copies the whole base, then each object found on both sides again as it goes in. In two chains {{chain_depth}} deep, every level copies what is left of the base, so one merge makes {{chain_copies}}. Java, given 256 MB on the machine that ran it, ran out of memory at {{java_merge_heap}}, before its stack. The fix: copy the base once, then merge into that copy in place. The result is the same.

### A null that removes the key {#null-removes}

"A null in the update should now remove the key instead of replacing the value. What changes?"

A new rule gives back nothing for a null update and otherwise hands on, as Append does, and Rules names it. The walk gains one line: leave the key out when the rule gives back nothing. A null under a key only the update has never reaches a rule, so the walk checks that too.

### Merging lists of objects by an id {#merge-by-key}

"Lists of objects should merge by an id field. How do you add it?"

Lists must hold objects first, so Arr's items become any value, and push needs a way to add one. The new rule carries the field's name, so set_rule needs a parameter, or a mode such as by-id:sku. It merges items with the same id through the Merger. The walk stays as it is.

### A rule the caller writes {#custom-rule}

"Callers want to plug in their own function for a path. What changes?"

A rule is one interface, so a caller's is one more class, registered under a mode name; Rules and JsonMerger gain a register method. The contract: change neither value, and give back a value nothing else holds.

{{figure: db-pair}}

{{fig:db-pair}} is a side run with a rule registered straight into Rules' modes. Returning berlin's own db let a put into live's db.user change berlin's; returning its copy left berlin alone.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a file for each class, as the reference does.

{{timeplan}}

Build documents first, with the checks before any change. Then the copy and the walk, with Overwrite inline. Then move it into a rule, and add Keep, Append and the default.

### In an implementation round {#stage-by-stage}

Documents are steps 1 to 4, the merge 5 and 6, rules 7 to 10. The tests that catch people: a refused put that leaves an object, -0 and 01, a replaced key that moves, a put into the result that reaches an input, null replacing a value, a rule for tags reaching db.tags, keep on an object, append on two numbers, and the default keep at the top.
