class Solution {
    public int minRemovals(int[] arr) {
        HashSet<Integer> seen = new HashSet<>();
        for (int x : arr) {
            seen.add(x);
        }
        return arr.length - seen.size();
    }
}
