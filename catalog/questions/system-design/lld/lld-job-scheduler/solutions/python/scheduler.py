from due_queue import DueQueue
from job import Job
from retry import RetryPolicy
from workers import WorkerPool


class Scheduler:
    """Keeps every job, starts the due ones on free workers, and decides what happens when a run ends."""

    def __init__(self, workers):
        self.jobs = {}
        self.queue = DueQueue()
        self.pool = WorkerPool(workers)
        self.retry = RetryPolicy(0, 0)

    def add(self, name, schedule):
        if not name or name in self.jobs or not schedule.valid():
            return False
        job = Job(name, len(self.jobs), schedule)
        self.jobs[name] = job
        self.queue.push(job)
        return True

    def tick(self, now):
        started = []
        while self.pool.has_free():
            job = self.queue.pop_due(now)
            if job is None:
                break
            job.start(now, self.pool.take())
            started.append(f"{job.name}@W-{job.worker}")
        return started

    def finish(self, name):
        job = self.running_job(name)
        if job is None:
            return False
        self.pool.release(job.worker)
        job.results.append("ok")
        job.failures = 0
        self.settle(job, "done")
        return True

    def fail(self, name, now):
        job = self.running_job(name)
        if job is None:
            return False
        self.pool.release(job.worker)
        job.results.append("failed")
        again = self.retry.next_try(job.failures, now)
        if again >= 0:
            job.failures += 1
            self.requeue(job, again)
        else:
            job.failures = 0
            self.settle(job, "failed")
        return True

    def cancel(self, name):
        job = self.jobs.get(name)
        if job is None or job.state != "waiting":
            return False
        self.queue.remove(job)
        job.state = "cancelled"
        return True

    def set_retries(self, retries, delay):
        if retries >= 0 and delay >= 0:
            self.retry = RetryPolicy(retries, delay)

    def job_of(self, name):
        return self.jobs.get(name)

    def running_job(self, name):
        job = self.jobs.get(name)
        return job if job is not None and job.state == "running" else None

    def settle(self, job, end_state):
        """A run ended for good: wait for the next due time, or stop in end_state if there is none."""
        if job.next_regular < 0:
            job.state = end_state
        else:
            self.requeue(job, job.next_regular)

    def requeue(self, job, due):
        job.state = "waiting"
        job.due = due
        self.queue.push(job)
