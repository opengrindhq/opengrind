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
        double limit = radius * radius;
        while (true) {
            // A point of the square around the circle, measured from the centre.
            double x = (2 * random.nextDouble() - 1) * radius;
            double y = (2 * random.nextDouble() - 1) * radius;
            double squared = x * x + y * y;
            if (squared <= limit) {
                return new double[] {xCenter + x, yCenter + y};
            }
        }
    }
}
