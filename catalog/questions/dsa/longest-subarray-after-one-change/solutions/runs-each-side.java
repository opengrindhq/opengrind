class Solution {
    public int longestAfterOneChange(int[] arr) {
        int n = arr.length;
        int[] upTo = new int[n];
        int[] fromHere = new int[n];
        Arrays.fill(upTo, 1);
        Arrays.fill(fromHere, 1);
        for (int i = 1; i < n; i++) {
            if (arr[i] > arr[i - 1]) upTo[i] = upTo[i - 1] + 1;
        }
        for (int i = n - 2; i >= 0; i--) {
            if (arr[i] < arr[i + 1]) fromHere[i] = fromHere[i + 1] + 1;
        }
        int best = 0;
        for (int v : upTo) best = Math.max(best, v);
        for (int i = 0; i < n; i++) {
            if (i >= 1) best = Math.max(best, upTo[i - 1] + 1);
            if (i + 1 < n) best = Math.max(best, fromHere[i + 1] + 1);
            // A whole number must fit strictly between the two neighbours.
            if (i > 0 && i < n - 1 && arr[i + 1] - arr[i - 1] >= 2) {
                best = Math.max(best, upTo[i - 1] + 1 + fromHere[i + 1]);
            }
        }
        return best;
    }
}
