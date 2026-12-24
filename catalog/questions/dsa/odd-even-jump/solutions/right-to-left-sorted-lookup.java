class Solution {
    public int oddEvenJumps(int[] arr) {
        int n = arr.length;
        // Walk from right to left. `first` maps each value to the right to the smallest index that holds it.
        // Its keys stay sorted.
        TreeMap<Integer, Integer> first = new TreeMap<>();
        int[] nextOdd = new int[n];  // -1 means no jump
        int[] nextEven = new int[n];
        for (int i = n - 1; i >= 0; i--) {
            int v = arr[i];
            Map.Entry<Integer, Integer> up = first.ceilingEntry(v);  // smallest value >= v
            int oddTo = up != null ? up.getValue() : -1;
            Map.Entry<Integer, Integer> down = first.floorEntry(v);  // largest value <= v
            int evenTo = down != null ? down.getValue() : -1;
            nextOdd[i] = oddTo;
            nextEven[i] = evenTo;
            first.put(v, i);  // i is smaller than every index stored so far
        }
        // canOdd[i]: a walk about to make an odd jump from i reaches the end. canEven works the same way.
        boolean[] canOdd = new boolean[n];
        boolean[] canEven = new boolean[n];
        canOdd[n - 1] = canEven[n - 1] = true;
        for (int start = n - 2; start >= 0; start--) {
            int afterOdd = nextOdd[start], afterEven = nextEven[start];
            canOdd[start] = afterOdd >= 0 && canEven[afterOdd];
            canEven[start] = afterEven >= 0 && canOdd[afterEven];
        }
        int good = 0;  // the first jump is always an odd one
        for (boolean can : canOdd) {
            if (can) good++;
        }
        return good;
    }
}
