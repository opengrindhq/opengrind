/** One message that passed its logger's level, before any destination formats it. */
class LogEvent {
    final long time;
    final String level;
    final String logger;
    final String message;

    LogEvent(long time, String level, String logger, String message) {
        this.time = time;
        this.level = level;
        this.logger = logger;
        this.message = message;
    }
}
