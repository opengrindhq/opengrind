class Solution {
    public boolean checkIfExist(int[] arr) {
        Set<Integer> seen = new HashSet<>();
        for (int i = 0; i < arr.length; i++) {
            int x = arr[i];
            int twice = 2 * x;
            boolean even = x % 2 == 0;
            int half = x / 2; // only a real half when x is even
            if (seen.contains(twice) || (even && seen.contains(half))) return true;
            seen.add(x); // added after asking, so x can't find itself
        }
        return false;
    }
}
