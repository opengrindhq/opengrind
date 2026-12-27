import java.util.Random;

class Solution {
    private final double radius;
    private final double xCenter;
    private final double yCenter;
    private final Random random = new Random();

    public Solution(double radius, double xCenter, double yCenter) {
        this.radius = radius;
        this.xCenter = xCenter;
        this.yCenter = yCenter;
    }

    public double[] randPoint() {
        // The share of the circle's area that lies nearer the centre than this point.
        double share = random.nextDouble();
        double distance = radius * Math.sqrt(share);
        double angle = 2 * Math.PI * random.nextDouble();
        return new double[] {xCenter + distance * Math.cos(angle), yCenter + distance * Math.sin(angle)};
    }
}
