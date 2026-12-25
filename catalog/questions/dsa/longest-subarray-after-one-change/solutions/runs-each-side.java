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
            // The runs next to position i, once its value is changed.
            int left = i >= 1 ? upTo[i - 1] : 0;
            int right = i + 1 < n ? fromHere[i + 1] : 0;
            if (i >= 1) best = Math.max(best, left + 1);
            if (i + 1 < n) best = Math.max(best, right + 1);
            if (i > 0 && i < n - 1) {
                // An integer must fit strictly between the two neighbours.
                int gap = arr[i + 1] - arr[i - 1];
                if (gap >= 2) best = Math.max(best, left + 1 + right);
            }
        }
        return best;
    }
}
