class Solution {
    public int oddEvenJumps(int[] arr) {
        int n = arr.length;
        // Walk from right to left. `first` maps each value to the smallest index that holds it, to the right.
        TreeMap<Integer, Integer> first = new TreeMap<>();
        int[] nextOdd = new int[n];
        int[] nextEven = new int[n];
        Arrays.fill(nextOdd, -1);
        Arrays.fill(nextEven, -1);
        for (int i = n - 1; i >= 0; i--) {
            Map.Entry<Integer, Integer> up = first.ceilingEntry(arr[i]);  // smallest value >= arr[i]
            if (up != null) nextOdd[i] = up.getValue();
            Map.Entry<Integer, Integer> down = first.floorEntry(arr[i]);  // largest value <= arr[i]
            if (down != null) nextEven[i] = down.getValue();
            first.put(arr[i], i);  // i is smaller than every index stored so far
        }
        boolean[] canOdd = new boolean[n];
        boolean[] canEven = new boolean[n];
        canOdd[n - 1] = canEven[n - 1] = true;
        for (int i = n - 2; i >= 0; i--) {
            if (nextOdd[i] >= 0) canOdd[i] = canEven[nextOdd[i]];
            if (nextEven[i] >= 0) canEven[i] = canOdd[nextEven[i]];
        }
        int count = 0;
        for (boolean b : canOdd) {
            if (b) count++;
        }
        return count;
    }
}
