class Solution {
    public int minRadius(int[] positions, int k) {
        int[] pts = positions.clone();
        Arrays.sort(pts);
        int n = pts.length;
        long r = 0;
        while (true) {
            int count = 0;
            int i = 0;
            while (i < n) {
                long first = pts[i];    // the leftmost enemy still standing
                long bomb = first + r;  // as far right as a bomb can go and still hit it
                count++;
                long reach = bomb + r;
                while (i < n && pts[i] <= reach) i++;
            }
            if (count <= k) return (int) r;
            r++;
        }
    }
}
