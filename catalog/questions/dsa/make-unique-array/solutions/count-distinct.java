class Solution {
    public int minRemovals(int[] arr) {
        HashSet<Integer> seen = new HashSet<>();
        for (int i = 0; i < arr.length; i++) {
            int value = arr[i];
            seen.add(value); // adding a value that is already there changes nothing
        }
        return arr.length - seen.size();
    }
}
