class Solution {
    public int[][] sortPoints(int[][] points) {
        Arrays.sort(points, (a, b) -> a[1] != b[1] ? Integer.compare(a[1], b[1]) : Integer.compare(a[0], b[0]));
        return points;
    }
}
