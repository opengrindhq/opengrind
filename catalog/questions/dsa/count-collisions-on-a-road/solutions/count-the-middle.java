class Solution {
    public int countCollisions(String directions) {
        // Leading L cars and trailing R cars leave the road without meeting anything, so trim them.
        int left = 0, right = directions.length();
        while (left < right && directions.charAt(left) == 'L') left++;
        while (right > left && directions.charAt(right - 1) == 'R') right--;
        // Every moving car left in the middle takes part in exactly one collision.
        int count = 0;
        for (int i = left; i < right; i++)
            if (directions.charAt(i) != 'S') count++;
        return count;
    }
}
