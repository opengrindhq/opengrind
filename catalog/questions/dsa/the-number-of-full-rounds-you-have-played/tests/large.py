"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_times(rng):
    # Any login and logout in the day, never the same minute.
    login = rng.int(0, 1439)
    logout = rng.int(0, 1439)
    if logout == login:
        logout = (login + 1) % 1440
    return {"login_time": "%02d:%02d" % (login // 60, login % 60), "logout_time": "%02d:%02d" % (logout // 60, logout % 60)}


def wide_sessions(rng):
    # Logged in for 23 hours and 59 minutes: the logout is the minute before the login.
    login = rng.int(0, 1439)
    logout = (login - 1) % 1440
    return {"login_time": "%02d:%02d" % (login // 60, login % 60), "logout_time": "%02d:%02d" % (logout // 60, logout % 60)}


def late_to_early(rng):
    # Log in between 18:00 and 23:59, log out between 00:00 and 06:00, so the session always crosses midnight.
    login = rng.int(18 * 60, 23 * 60 + 59)
    logout = rng.int(0, 6 * 60)
    return {"login_time": "%02d:%02d" % (login // 60, login % 60), "logout_time": "%02d:%02d" % (logout // 60, logout % 60)}
