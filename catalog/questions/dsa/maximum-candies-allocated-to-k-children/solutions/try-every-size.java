class Solution {
    public int maximumCandies(int[] candies, long k) {
        int largest = 0;
        for (int c : candies) largest = Math.max(largest, c);
        // From the largest pile down: the first size that feeds k children is the largest that does.
        for (int size = largest; size > 0; size--) {
            long shares = 0;
            for (int c : candies) shares += c / size;
            if (shares >= k) return size;
        }
        return 0;
    }
}
