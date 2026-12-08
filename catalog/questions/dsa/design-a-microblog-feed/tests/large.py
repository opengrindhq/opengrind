"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 29999  # the most method calls the constraints allow, not counting the constructor


def churn(rng):
    # Posts, reads, follows and unfollows mixed together across 500 users. Every post id is used once.
    posts = rng.sample(range(0, 10001), 9000)
    calls, inputs = ["Microblog"], [[]]
    used = 0
    for _ in range(CALLS):
        roll = rng.int(0, 99)
        if roll < 40 and used < len(posts):
            calls.append("publish_post")
            inputs.append([rng.int(1, 500), posts[used]])
            used += 1
        elif roll < 75:
            calls.append("get_feed")
            inputs.append([rng.int(1, 500)])
        else:
            follower = rng.int(1, 500)
            followee = rng.int(1, 500)
            if followee == follower:
                followee = follower % 500 + 1
            calls.append("follow" if roll < 88 else "unfollow")
            inputs.append([follower, followee])
    return {"calls": calls, "inputs": inputs}


def lonely_reader(rng):
    # Nine thousand posts by everyone but user 1, then reads by user 1, who follows nobody.
    posts = rng.sample(range(0, 10001), 9000)
    calls, inputs = ["Microblog"], [[]]
    for post in posts:
        calls.append("publish_post")
        inputs.append([rng.int(2, 500), post])
    while len(calls) < CALLS + 1:
        calls.append("get_feed")
        inputs.append([1])
    return {"calls": calls, "inputs": inputs}


def one_busy_author(rng):
    # User 500 writes ten thousand posts; user 1 follows them and reads the feed again and again.
    posts = rng.sample(range(0, 10001), 10000)
    calls, inputs = ["Microblog", "follow"], [[], [1, 500]]
    for post in posts:
        calls.append("publish_post")
        inputs.append([500, post])
    while len(calls) < CALLS + 1:
        calls.append("get_feed")
        inputs.append([1])
    return {"calls": calls, "inputs": inputs}
