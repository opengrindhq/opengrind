/** How long each step lasts, in whole seconds. */
class Timing {
    final int green;
    final int yellow;
    final int clearance;
    final int walk = 10;

    Timing(int green, int yellow, int clearance) {
        this.green = Math.max(1, green);
        this.yellow = Math.max(1, yellow);
        this.clearance = Math.max(0, clearance);
    }
}
