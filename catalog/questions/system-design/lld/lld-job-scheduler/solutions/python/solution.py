from scheduler import Scheduler
from schedules import Every, Once


class JobScheduler:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, workers):
        self.scheduler = Scheduler(workers)

    def schedule_once(self, name, at):
        return self.scheduler.add(name, Once(at))

    def schedule_every(self, name, start, interval):
        return self.scheduler.add(name, Every(start, interval))

    def tick(self, now):
        return self.scheduler.tick(now)

    def finish(self, name):
        return self.scheduler.finish(name)

    def fail(self, name, now):
        return self.scheduler.fail(name, now)

    def cancel(self, name):
        return self.scheduler.cancel(name)

    def set_retries(self, retries, delay):
        self.scheduler.set_retries(retries, delay)

    def status(self, name):
        job = self.scheduler.job_of(name)
        return "" if job is None else job.state

    def runs(self, name):
        job = self.scheduler.job_of(name)
        return 0 if job is None else job.runs

    def results(self, name):
        job = self.scheduler.job_of(name)
        return [] if job is None else list(job.results)
