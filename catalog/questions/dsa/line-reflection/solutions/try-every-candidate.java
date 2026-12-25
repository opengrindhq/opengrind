class Solution {
    public boolean hasReflectionLine(int[][] points) {
        HashSet<String> seen = new HashSet<>();
        for (int[] p : points) seen.add(p[0] + "," + p[1]);
        int firstX = points[0][0];
        for (int[] other : points) {
            int total = firstX + other[0]; // this line stands at total / 2
            int matched = 0;
            for (int[] p : points) {
                int mirror = total - p[0];
                if (!seen.contains(mirror + "," + p[1])) break;
                matched++;
            }
            if (matched == points.length) return true;
        }
        return false;
    }
}
