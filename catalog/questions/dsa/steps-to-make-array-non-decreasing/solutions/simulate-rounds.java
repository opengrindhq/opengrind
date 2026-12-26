class Solution {
    public int totalSteps(int[] nums) {
        int[] arr = nums;
        int steps = 0;
        while (true) {
            // An element survives the step unless it is smaller than the element before it in the current array.
            int[] kept = new int[arr.length];
            int size = 0;
            for (int i = 0; i < arr.length; i++) {
                if (i == 0 || arr[i] >= arr[i - 1]) kept[size++] = arr[i];
            }
            if (size == arr.length) return steps;
            arr = Arrays.copyOf(kept, size);
            steps++;
        }
    }
}
