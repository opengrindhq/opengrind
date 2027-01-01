class Solution {
    public double areaOfEllipse(double a, double b) {
        double area = Math.PI; // a circle of radius 1
        for (double stretch : new double[]{a, b}) {
            area *= stretch;
        }
        return area;
    }
}
