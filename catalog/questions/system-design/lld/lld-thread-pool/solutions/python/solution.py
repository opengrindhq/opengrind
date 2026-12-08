from pool import Pool


class ThreadPool:
    """The class the tests call. It passes calls to the pool and turns "nothing" into each method's answer."""

    def __init__(self, workers):
        self.pool = Pool(workers)

    def submit(self, name, cost, at):
        return self._id_of(self.pool.submit(name, cost, 0, False, at))

    def advance(self, now):
        self.pool.advance(now)

    def status(self, task):
        return self.pool.status_of(task)

    def worker_of(self, task):
        return self.pool.worker_of(task)

    def finished(self):
        return self.pool.finished_ids()

    def idle_workers(self):
        return self.pool.idle_count()

    def queue_size(self):
        return self.pool.queue_size()

    def submit_failing(self, name, cost, at):
        return self._id_of(self.pool.submit(name, cost, 0, True, at))

    def failed(self):
        return self.pool.failed_ids()

    def shutdown(self, at):
        return self.pool.shutdown(at)

    def shutdown_now(self, at):
        return self.pool.shutdown_now(at)

    def terminated(self):
        return self.pool.terminated()

    def set_policy(self, policy):
        return self.pool.set_policy(policy)

    def submit_priority(self, name, cost, priority, at):
        return self._id_of(self.pool.submit(name, cost, priority, False, at))

    @staticmethod
    def _id_of(task):
        return "" if task is None else task.id
