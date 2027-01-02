## The question {#question}

Build a service that lets people walk around a shared 3D scene in a headset. Maya, in Madrid, has a private lesson on a jet engine. Ken, her trainer, is in Singapore. They stand at the same engine, and each sees it from their own side.

{{figure: question}}

The scenes are too big for a headset, so our servers must draw them. That gives us one problem to keep in mind.

When Maya turns her head, the picture has to follow within {{motion_limit}}, or she starts to feel sick. A picture from a server takes four times that long to reach her. How can this work at all? Step 2 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Can the headset draw the scene itself? | No, our scenes are far too big. It can draw a plain empty room, and it can move a finished picture around. |
| How far may the picture lag behind a moving head? | {{motion_limit}}. Beyond that, people start to feel sick. |
| Are the people in a room near each other? | No. A trainer can be on another continent. A room holds up to 20 people. |
| What does "the same view" mean, if each stands somewhere else? | The same things in the same places, and one answer to who holds what. Seeing someone else about a quarter of a second late is fine. |
| What connection do people have? | Good home Wi-Fi, most of the time. It should still work, looking worse, on a quarter of what the full picture needs. |
| What must never happen? | A view that has stopped without telling the person. And anything from a private room shown to someone outside it. |

So the service must do five things.

- Draw a big scene on our servers, and show it in a headset that never stops moving.
- Let people in different places share a room, and agree on what is in it.
- Look worse on a weak connection, without making anyone sick.
- Say so when the view has stopped, and bring it back.
- Keep a private room's pictures and events from everyone outside it.

It should tell people about a stopped view within {{warn_ms}}. If one of our servers dies, the view should be back in about {{back_within}}.

We're not building voice, which is sent on its own like any group call. We also leave out making scenes and recording sessions.

## The numbers that matter {#numbers}

Three numbers steer the design.

- **{{motion_limit}} of lag, at most.** No trip to a server fits in that, so some work has to stay on the headset.
- **{{frames_per_s}}, the headset shows a picture.** That leaves a graphics card about a hundredth of a second for each one. Our scenes fill that time, so one card serves one person.
- **{{peak_people}} at the busiest time.** So we run that many graphics cards. They are the biggest cost, and that keeps spares few and shared.

These and the smaller ones are our own assumptions. In an interview, say yours out loud.

{{all-numbers}}

## Step 1: Draw the scene on a server {#draw-far}

The jet engine's model is {{scene_size}}. The headset has {{headset_memory}} of memory, a small chip and a battery. It can't even hold the engine.

> Think first: The engine's model is too big for the headset. What's the simplest way to show it to Maya?

Let a server draw it. The server has a strong graphics card, a **GPU**, so we'll call it a GPU server.

The headset sends Maya's **pose**: where her head is, and which way it points. The GPU server draws the engine as seen from there, once for each eye. It compresses the two pictures as video and sends them back. The headset unpacks them and shows them.

One such pair of pictures is a frame, and this happens {{frames_per_s}}.

| Option | Verdict |
|---|---|
| Cut the scene down until the headset can draw it | Works at a cost: right for simple scenes, but a trainee has to see the real engine's small parts |
| Draw on a server and send video | Our pick |

Could one video serve everyone in the room? No. Maya and Ken stand in different places and look different ways, so each needs their own picture. That's the cost: one person keeps one GPU busy.

There's a bigger problem. By the time a frame reaches Maya's eyes, her head has moved on.

## Step 2: Keep the picture still when the head turns {#turn-late}

A frame takes {{frame_delay}} from Maya's head to her eyes. Say she turns right at {{turn_speed}}. While the frame travels, her head moves {{late_angle}}, so the engine is drawn that far from where it should be. It seems to swim as she turns, and she feels sick.

> Think first: A frame is {{frame_delay}} old when Maya sees it, and we're allowed {{motion_limit}}. What can fix it?

Look at where the time goes.

{{figure: delay-parts@whole-trip}}

Half of it, {{round_trip}}, is the network, so moving the server closer sounds right. But take the distance away completely, and drawing, sending, opening and showing it still take {{next_door_delay}}.

{{figure: delay-parts@next-door}}

Drawing more frames a second doesn't help either. Each one makes the same trip, so each one is just as late.

So let the headset make the last correction. Each frame carries the pose it was drawn for. Just before the screen lights up, the headset reads its own sensors. It works out how far the head has turned since that pose, and shifts the finished picture back by that much.

{{figure: head-turn@late}}

The frame was drawn for a head pointing straight ahead. Maya now points {{late_angle}} to the right. So the headset shifts the picture {{late_angle}} to the left, and the engine is back where it really stands.

{{figure: head-turn@shifted}}

This is **reprojection**, also called timewarp. It's cheap, because it moves a picture and doesn't draw the scene. We'll call the part of the headset that does it the corrector.

There are now two loops, as {{fig:two-loops}} shows. The short one, from head to screen, stays inside the headset and takes {{warp_delay}}. The long one brings new frames. The short loop runs for every refresh of the screen, even when no new frame has come.

{{figure: two-loops}}

It fixes a turn. It can't fully fix a lean, because near things should slide more than far ones; Go deeper comes back to that. And it can't make other people's moves any fresher.

It also leaves a hole. The picture moved left, so there's nothing to show at the right edge. That's the side Maya is turning toward.

## Step 3: Draw for where the head will be {#aim-ahead}

While Maya turns right, every frame ends {{late_angle}} too soon on that side. She sees a black strip at the edge, and it moves with her. Here she is from above.

{{figure: from-above@strip}}

> Think first: Maya is turning steadily, and every frame arrives drawn for where she was looking. What could the headset send instead?

Ask for the frame she'll need, not the one she needs now. The headset knows how fast her head is turning. It also knows how long recent frames took, about {{frame_delay}}.

So it sends the pose it expects her to have when the frame lands. In a steady turn, that's {{late_angle}} further on.

This is **pose prediction**. The message is small:

```json
{ "frame": 42, "head_at": [1.2, 1.6, 0.4], "turned_to": 8, "lands_in_ms": 80 }
```

Now the frame arrives drawn for almost the right view. The corrector only has a small leftover to fix.

{{figure: from-above@aimed}}

Sending the pose more often wouldn't do this. The frame would still land {{frame_delay}} after the pose it was drawn for.

The cost is that it's a guess. It's good while the head keeps doing what it was doing. But Maya was sitting still a moment ago, and now Ken calls her name.

## Step 4: Cover a turn nobody saw coming {#wider-frame}

Ken calls out while a frame is on its way. Maya goes from still to {{turn_speed}}. The guess for that frame said "still", so the frame ends too soon again.

> Think first: A frame is already on its way when Maya suddenly turns. How do we avoid a black edge?

First, how big is the miss? Her head speeds up evenly while the frame travels. So on average it turns at half its full speed, and it gets half as far: {{start_miss}}.

{{figure: head-angle@real}}

On her view, that's a thin gap at the edge.

{{figure: from-above@surprised}}

No guess could have helped, since nothing in a still head says it's about to move.

So draw a little more than she can see. The GPU server adds {{margin_deg}} on every side: enough for that miss, with a little to spare. When the guess is wrong, the corrector slides the picture into that border, not into black. This is **overscan**.

{{figure: from-above@wider}}

| Option | Verdict |
|---|---|
| Draw the whole world around her, every frame | Works at a cost: {{sphere_pixels}} the pixels of our frame with its border. It suits a filmed show, where many people share one video |
| A border the size of a likely mistake | Our pick |

The border only has to cover the guess's mistakes, so it can be small. It still isn't free. On a flat picture, things near the edge are stretched. So the border makes each frame {{margin_pixels}} as many pixels.

A violent turn outruns even this. Then the corrector fades the edge to dark for a few frames. People notice that less than a hard black line.

So far, every frame has arrived whole. On Wi-Fi, they don't.

## Step 5: Don't wait for a lost packet {#lost-pieces}

A frame is too big to send in one go, so it travels as about {{frame_packets}}. A packet is the small unit a network carries.

Say Wi-Fi loses {{loss_share}} of them, each on its own. A frame is whole only if every one of its packets gets through. So {{broken_frames}} of frames arrive with a hole.

> Think first: One packet of a frame is lost on Maya's Wi-Fi. What should the headset do?

The usual answer on the internet is to send it again. TCP, the protocol behind web pages, does that for you, and it delivers everything in order.

{{figure: resend-wait}}

{{fig:resend-wait}} shows the trouble. The lost packet costs another round trip. Meanwhile TCP holds back every newer frame behind it. By the time the hole is filled, the frame is too old to show.

So send the repair along with the frame. For every {{frame_packets}}, the GPU server adds {{repair_packets}} more, worked out from the others. From any {{frame_packets}} that arrive, the headset can rebuild the rest. {{fig:repair}} shows the idea with a single repair packet, which holds the sum of four others.

{{figure: repair}}

This is **forward error correction**. Real codes are cleverer than a sum, so they can fill several holes.

| Option | Verdict |
|---|---|
| TCP, which sends again what was lost | Breaks: every newer frame waits behind the lost one |
| UDP, asking again for only the missing packet | Works at a cost: newer frames get through, but the repaired one lands too late to be worth showing |
| UDP, with repair packets sent up front | Our pick |

UDP is the other basic protocol. It sends packets and never holds back new ones to wait for old.

If too many packets are lost, the headset still doesn't wait. It skips the frame, and corrects the last good one again until a whole one comes.

The repair costs a tenth more data, all the time. And it's sized for packets lost one by one, while Wi-Fi often loses them in bursts.

A bigger burst costs the frame. It costs the next few too, because video sends only what changed since the frame before. That's about {{lost_run}} until the server hears of it. Go deeper shows how the stream recovers.

Repair helps when a few packets go missing. It doesn't help when the connection is too narrow for the stream.

## Step 6: Shrink the picture, never delay it {#narrow-link}

Someone at Maya's home starts a big download. The stream needs {{full_rate}}, and her Wi-Fi now has room for {{weak_link}}. Frames pile up at the narrow point.

{{figure: queue-grows}}

About twice as much goes in as gets through. So after one second, a new frame waits {{late_after_second}} before it even gets through. It was drawn for where she looked a second ago, and no border covers that.

> Think first: The stream is twice as big as Maya's Wi-Fi can now carry. What gives?

A film hides this by keeping a minute of video ready. We can't, because Maya's next frame depends on where she'll look.

So always send less than the connection carries. The headset reports when packets arrive. When they start to spread out, a queue is forming: a line of packets waiting their turn.

The GPU server then moves down a rung, before the queue grows. Changing the size of the stream to fit the connection is **adaptive bitrate**.

Each rung gives up what Maya notices least.

{{figure: rungs}}

1. Keep only the middle of the view sharp. That takes {{middle_rate}}, which just fits.
2. If packets still queue, send half as many new frames too. That takes {{half_rate}}, under a quarter of the full stream.

These rates include each rung's repair packets. The corrector still runs for every refresh, so Maya's own head stays smooth on both. But with half the frames, Ken moves in jumps. Soft edges are harder to notice than that, so they come first.

Move down at once, and climb back slowly, or the picture will flicker between rungs. A smaller frame on a slower link may also take a little longer to arrive. The headset times every frame, so it aims that much further ahead.

Sometimes even the lowest rung doesn't fit. Then we stop the stream, and try the lowest rung again every few seconds. Step 9 says what Maya sees.

Maya can now look around the engine on her own. But Ken is on another continent.

## Step 7: Draw close to each person {#near-each}

Ken joins from Singapore, and our GPU servers are near Madrid. His frames take {{far_delay}}.

> Think first: Ken's frames cross half the world and take {{far_delay}}. Where should his be drawn?

Here's why that's too long. When Ken starts to turn, the guess says "still", as it did for Maya. In the first {{frame_delay}} he turns as far as she did. By then he's at full speed, and two thirds of the trip is still to come.

So the guess misses by {{far_miss}}, and the border is {{margin_deg}}.

{{figure: far-miss}}

So run GPU servers in several **regions**, places in the world where we have machines. A new part, the session service, decides who gets which.

When Ken joins, his headset times a round trip to the nearest few regions. The session service gives him a GPU server in the quickest. Maya keeps hers near Madrid. Each GPU server loads its own copy of the scene from the scene store, which keeps every scene's files.

| Option | Verdict |
|---|---|
| One region, and a wider border for Ken | Breaks: that border needs {{wide_pixels}} the pixels of a plain view, more than a GPU can draw in time |
| One region halfway between them | Breaks: it's far from both, so both borders are too small |
| A GPU server near each person | Our pick |

Both now have frames about {{frame_delay}} old, and the same small border covers both.

The cost is that GPUs are spread over the world, and each region needs room for its own busy hour. Some people are still far from every region. If someone's round trip is over {{max_trip}} everywhere, the border can't cover a sudden turn. We tell them so at the door, rather than let them in to see a dark edge at every sudden turn.

There are now two copies of the room, thousands of kilometres apart. They can disagree.

## Step 8: Give each room one owner {#one-owner}

Maya and Ken both grab the wrench. Maya's GPU server shows it in her hand, and Ken's shows it in his. Both can't be right.

{{figure: two-hands@two-copies}}

> Think first: Maya and Ken grab the same wrench at almost the same moment. Who decides?

The two GPU servers can't settle it between themselves. Each hears of the other's grab only after showing its own, and neither has the last word.

So give the room one owner. A room server holds the true room: where everyone is, and who holds what.

It takes grabs in the order they reach it. The first one gets the wrench, and the second is told no. Such a server is called an **authoritative server**.

{{figure: two-hands@one-owner}}

GPU servers send it what their person does. {{updates_per_s}}, it sends every GPU server in the room the same numbered update. Each one draws from that update, for its own person's pose. So the room is the same for everyone, and the view is not.

```json
{ "grab": "wrench", "by": "Ken", "id": "ken-17" }
{ "update": 5021, "wrench": "Maya", "answers": { "ken-17": "no" } }
```

Your own hand still moves with you as usual. The wrench leaves the table only when the room server says yes. Showing the grab at once, and undoing it on a no, would feel quicker. But now and then the wrench would jump out of a hand.

Two things can go wrong with a grab. It can be lost on the way, so Maya's headset sends it again until the room server's answer comes back. The id stays the same, so a repeat isn't a second grab. Letting go works the same way.

And the holder can vanish. If nothing new comes from Maya's headset for {{free_after}}, the room server puts the wrench back on the table. That's long enough for a short drop.

The cost is waiting. A grab waits for the room server, which has to run somewhere. We put it near Madrid, because Maya, the learner, does most of the grabbing. For a bigger room, pick the region whose furthest person is nearest.

So Ken waits {{grab_far}} to see the wrench in his hand. That's the trip to Madrid and back, a short wait for the next update, and a new frame.

And whoever is nearer wins a close race. Going by the time on each headset would be fairer. But then the clocks must agree, and every grab must wait in case an earlier one is still on its way.

Each also sees the other move {{others_delay}} late. That's fine for other people's moves. It would be terrible for your own head, which is why the head's loop never comes this way.

Two long chains now feed Maya's eyes: the frames, and the room. Either can stop.

## Step 9: Never freeze in silence {#say-stopped}

Maya's frames stop. Her headset keeps correcting the last one, so she can still look around, and everything seems fine. Ken is standing by the engine. In truth, he walked off ten seconds ago.

{{figure: still-view@looks-fine}}

The corrector hides a late frame so well that it also hides a dead stream.

> Think first: Maya's stream has stopped, but she can still look around the last picture. How does she find out?

The GPU server can't tell her, because it may be the very thing that stopped. So the headset measures how old the view is. It watches two ages.

- The frames' age: how long since a whole frame arrived.
- The room's age: how long since the room last spoke. The GPU server writes on each frame how long ago it heard from the room server.

Why two? Say the link from Maya's GPU server to the room server breaks. Fresh frames still pour in, all showing an old room. Only the second age catches that.

The room server sends its updates even when nothing moves, so silence always means trouble. A message sent at a steady pace for that reason is a **heartbeat**.

{{figure: silence}}

When either age passes {{warn_ms}}, a notice appears: your view has stopped. When either passes {{safe_s}}, the picture fades to a plain room. An old room is as wrong as a missing frame, so both ages end the same way. In the shared room, the others see Maya turn grey.

{{figure: still-view@told}}

Why not keep the last picture up, with a notice on it? If Maya takes a step, the whole picture steps with her, and that makes people sick. The headset draws the plain room itself, so it moves correctly.

The cost is that a bad moment on Wi-Fi now shows. To stop it blinking, the view returns only after a second of steady frames and updates.

The plain room is safe, but it isn't the lesson. If her GPU server has died, or lost the room, waiting won't bring it back.

## Step 10: Have another GPU server ready {#ready-spare}

Maya's GPU server dies. A new one must first load {{scene_size}} of engine, and that takes {{scene_load}}. She'd spend all of it in the plain room.

> Think first: Maya's GPU server has died, and loading the engine on a new one takes {{scene_load}}. How do we bring her back in seconds?

Keep a few GPU servers running in each region with the scene already loaded. Each is a **warm spare**.

{{figure: recovery}}

1. Either age passes {{safe_s}}, and Maya's headset asks the session service for help.
2. The session service asks her GPU server three things. Are you drawing? Do you hear the room? Do you hear Maya? A server that only answers "I'm up" could still be useless to her.
3. If the only no is about the room, the room server itself may be dead. The session service checks that first. If it is, a new room server starts, and nobody moves.
4. If any other answer is no, or none comes within a second, or only her server has lost the room, it ends the old session. It tells the room server to refuse that session from now on.
5. Only then does it start Maya's session on a spare. The spare asks the room server for the room as it is now, and starts to draw.

The order matters. The old server may only be slow, or cut off. If it comes back, it must not move Maya's hands or send her frames. The room server now refuses it, and her headset takes frames only from the new session.

She's back in about {{back_within}}: the silence, the questions, the start on a spare and a second of steady frames. The room is as she left it, because it never lived on the GPU server.

If her own Wi-Fi is down, the headset can't ask for help. Then nobody moves her. Her session waits a few minutes, and the frames return with the Wi-Fi.

And if we stopped the stream because it didn't fit her connection, her GPU server says so. Nobody moves her then either, since a spare would meet the same Wi-Fi.

| Option | Verdict |
|---|---|
| Move her onto a GPU that's already busy | Breaks: one person fills its time, so both would get half their frames |
| Two GPU servers for every person, both drawing | Works at a cost: the switch is almost instant, and it doubles the biggest bill we have |
| A few shared spares with the scene loaded | Our pick |

For {{peak_people}}, one in ten spare means {{gpus}}. That's a floor, as Go deeper explains. A spare holds only a few scenes, so we keep spares for booked lessons and popular scenes. Anyone else waits in the plain room with a progress bar.

A GPU server is now handed from one person to the next. What was on it?

## Step 11: Tie every stream to one person and one room {#one-room-only}

Maya's private lesson ends. Her GPU server goes to Priya, who is visiting a car showroom. The last picture of the lesson is still in its memory.

{{figure: wrong-eyes@ways}}

> Think first: Priya is about to get the GPU server that Maya just left. What has to happen first?

Priya's first frame would overwrite Maya's last one. But until it does, or if it fails, the old picture is the one that gets sent. A guest list doesn't help here, since Priya never asked to join the lesson.

So a session belongs to one person in one room, and it's destroyed at the end.

- At the start, Maya signs in. The session service checks who she is, and looks for her on the room's guest list. Then it starts a new session on the GPU server, with a pass: a signed note that says which room it's for and when it runs out. The room server talks to nobody without a live pass.
- On the way, every packet is locked with a **session key**, a secret made for this session alone. That covers the frames coming down, and the poses and grabs going up.
- Between our own servers, every link is locked too, and each end proves who it is. Ken's grabs cross half the world to the room server, and they're as private as the picture.
- At the end, the session is stopped and its memory is wiped, the lesson's scene included. The key is thrown away. Only then may Priya have the server.

The key needs care. The headset and the GPU server each make half of it. If they simply swapped halves over the open network, someone in between could hand each of them a half of their own.

So the halves go through the session service, over connections that are already secure. It knows both ends, so it can vouch for whose half it is.

{{figure: wrong-eyes@stops}}

Each way out now has its own stop. Someone uninvited isn't on the list. Priya gets a clean server. A packet sent to the wrong headset can't be opened there.

The cost is time. A used server is out of work while it's wiped and loads the next scene. If a wipe can't be confirmed, the server isn't used again until it has restarted clean. And we can't stop an invited guest from filming their own screen.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is one turn of Maya's head.

{{figure: flow-turn}}

Notice where the last step gets its pose: from the headset's own sensors, never from the network.

The second is a grab. Here Ken picks up the wrench, and it's free.

{{figure: flow-grab}}

The room server saves who holds what before it tells anyone. So if it dies, its replacement knows.

The third is how Maya got in.

{{figure: flow-join}}

Here's what each part keeps, and for how long.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: what the headset does by itself, what happens when frames stop, and who owns the room. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how much lag, who is where, what must never happen |
| 12 | Steps 1 to 4: draw on a server, shift on the headset, guess ahead, add a border |
| 8 | Steps 5 and 6: lost packets and narrow connections |
| 8 | Steps 7 and 8: a server near each person, one owner for the room |
| 12 | Steps 9 to 11: stopped views, spares and private rooms |

Start with the lag budget. One sum, a frame's trip against {{motion_limit}}, decides the whole shape. Bring in the others only when they decide something.

Expect a push on one of these.

- She leans instead of turning. What goes wrong?
- A whole burst of packets is lost. How does the picture recover?
- The room server dies. What does everyone see?
- You remove someone in the middle of a private lesson. How fast are they out?
- What does this cost, and what would you cut?

Each is answered under Go deeper. Here's what each level should show.

{{levels}}

## Recap {#recap}

We followed one frame from Maya's head to her eyes, and fixed what goes wrong in the order she'd meet it.

1. The scene is too big: a server draws it and sends video.
2. The frame is late: the headset shifts it at the last moment.
3. The edge is empty: draw for the pose to come, with a small border.
4. Packets go missing: send repair packets, and never wait.
5. The connection narrows: shrink the picture before a queue forms.
6. Ken is far away: a GPU server near each person, and one owner for the room.
7. The view stops: watch two ages, say so, and move to a spare.
8. The server is reused: wipe it, and lock every stream to one person and one room.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When she leans, and her own hands {#lean}

The corrector shifts the whole picture by one amount. That's right for a turn. When Maya leans to the side, near things should slide more than far ones, as they do through a train window.

{{figure: lean}}

So the GPU server also sends a **depth map**: how far away each pixel is. The corrector then slides near pixels more.

That opens gaps behind them. In {{fig:lean}}, the piece of wall behind the wrench was hidden when the frame was drawn, so nobody has a picture of it. The corrector fills the gap from the wall around it. For a small lean and a fast next frame, it's hard to see.

Her own hands are worse. They're close, and she knows exactly where they should be. So the headset draws them itself, from its own tracking, on top of the frame. A small tool can go the same way once she holds it.

### Sharp where she looks {#eyes}

An eye sees fine detail only in a small spot in the middle. Some headsets follow the eyes and tell the server where that spot is. Drawing sharply only there is **foveated rendering**.

The catch is the same late frame. An eye can jump to a new spot before the next frame has made its {{frame_delay}} trip. So the sharp area has to be much wider than the spot itself, wide enough to still cover the eye after a typical jump.

Without eye tracking, keep the middle of the view sharp, as the first rung in step 6 does. People mostly turn their heads to look at things. It saves less, and it's softer when she looks out of the corner of her eye.

### After a frame is lost {#after-loss}

Video mostly sends what changed since the frame before. So one lost frame spoils the ones built on it, even when they arrive whole.

{{figure: after-loss}}

The headset says which frame it last had whole. Until the server hears that, it keeps building on the lost one, so about {{lost_run}} can't be shown.

Meanwhile the corrector keeps using the last good frame. In a steady turn, Maya's head goes about {{gap_angle}} further in that time, and the border of {{margin_deg}} still covers it.

Then the server builds the next frame on the last one the headset confirmed. Sending a complete fresh frame would also work. But it's several times bigger than a normal one, so on a weak connection it makes a queue and loses more.

We could build every frame on a confirmed one from the start. Then a loss would cost one frame only. But each frame would describe a longer stretch of change, so it would need more data, all the time. It's worth it on a connection that keeps losing bursts.

### A room server dies {#room-dies}

The room server tells the session service "here" every second. After three missed in a row, the session service starts a new room server.

{{figure: room-dies}}

Everyone in the room loses it at once, so every headset calls for help after a second. Every GPU server gives the same answer: I'm drawing, and I don't hear the room. Moving all of them to spares would fix nothing.

So if the room server has just missed its message to the session service too, nobody moves. If its messages still come, but several people in the room call, it's cut off from them. Then it's replaced at once.

The old one may only have been cut off. So every owner gets a number, its term, one higher than the last: 4, then 5. A number used this way is a **fencing token**. GPU servers and the room store refuse anything with an older number.

The new one starts in this order.

1. The session service gives it the term, and the list of sessions that are live now. It talks to nobody else until the session service says so. A guest who was removed, or a GPU server that was replaced, is still refused.
2. It writes its term to the room store. From here on, the old one can't save anything.
3. Only then does it read who holds what.

Where everyone is was never saved, and needn't be: each GPU server sends its person's latest pose again. People see the notice, then the plain room. It lasts about as long as in step 10: up to three seconds to be sure, about one to start, and a second of steady updates.

A grab the old one saved is kept. A grab it never saved was never answered either, so the headset sends it again.

The session service runs in several copies over one database, so losing a copy stops nothing. If all of it is down, nobody can join, be moved or be removed. A running lesson carries on only until its passes run out, within a minute. Then everyone sees the notice and the plain room until the service is back.

That's a choice. A longer pass would ride out a longer outage. But it's also how long a removed guest could stay if nothing else worked, as the next section shows.

### Removing someone from a room {#removed}

Ken removes a guest in the middle of a private lesson. The order of the steps decides how fast the guest is out.

1. The session service takes them off the guest list, so they can't rejoin.
2. It marks their session as ended, and tells the room server to refuse it. No new update reaches their GPU server.
3. It ends the session on that GPU server, which stops the frames and wipes the memory.

The guest may still see the frames already on their way, and the last picture until their headset clears it. That's a moment, not a minute.

What if the message to the room server is lost? It's sent again until it's answered. As a backstop, a pass runs out by itself after a minute unless the session service renews it. So a guest who was removed can't be renewed, whatever else fails.

### The cost of a GPU each {#gpu-bill}

{{gpus}} is a floor. Servers being wiped and reloaded are extra. And each region needs enough for its own evening, which comes at a different hour from the others'.

There's sending to pay for too. Everyone on the full stream at once adds up to about {{all_sent}}. Starting people on the middle rung cuts that by more than half.

The big saving is lighter scenes. If a showroom takes under half of a GPU's time, two people can share one. Then the GPU has to keep their memory apart in hardware. Private rooms don't share at all.

When a region is full, try the next one, if the round trip there is under {{max_trip}}. Otherwise show a queue with an honest wait. Booked lessons have their servers held.

Each region should be split over two sites. Losing one takes far more servers than one in ten, so spares won't cover it. Booked lessons move first, and the rest wait in the plain room.

### What to watch {#watch}

Averages hide the person who feels sick. So watch the worst one in a hundred sessions, by region and by headset.

- How often the edge goes dark. It means the border or the guess is too small.
- Frames skipped, and how long people spend on each rung.
- Notices shown, and how many people leave within a minute of one.
- How old the view was each time it returned, against the {{back_within}} we promised.

Test the privacy, too. In a test session, plant a marked picture, end it, and search the next session's memory and first frames for the mark. Run that on every kind of server, all the time. If the mark ever shows up, stop reusing servers until you know why.

### Other ways {#other-ways}

**Split the drawing.** The headset draws what's near, such as hands and tools, and the server draws what's far. Far things barely move when she leans, so late frames hurt less. It needs scenes made in two parts, and a headset with power to spare.

**Send a filmed sphere.** For people who only watch, film the scene from a few spots in every direction. Everyone at a spot shares one video, and no GPU is needed for each. But nobody can walk around or pick anything up.

**Draw on a computer at home.** A PC in the same house takes away the long trip, and the rest of the design stays the same. It's a good choice for people who own one. Our trainees mostly don't.
