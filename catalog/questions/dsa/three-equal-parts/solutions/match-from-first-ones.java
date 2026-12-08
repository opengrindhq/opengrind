class Solution {
    public int[] threeEqualParts(int[] arr) {
        int n = arr.length;
        ArrayList<Integer> ones = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (arr[i] == 1) ones.add(i);
        }
        if (ones.isEmpty()) return new int[] {0, 2};
        if (ones.size() % 3 != 0) return new int[] {-1, -1};
        // Each part holds the same number of ones, so the cut points follow from where the ones are.
        int t = ones.size() / 3;
        int p1 = ones.get(0), p2 = ones.get(t), p3 = ones.get(2 * t);
        int length = n - p3;
        // The last part, from its first 1 to the end, is the pattern that the first two parts must match.
        for (int k = 0; k < length; k++) {
            if (arr[p1 + k] != arr[p3 + k] || arr[p2 + k] != arr[p3 + k]) return new int[] {-1, -1};
        }
        return new int[] {p1 + length - 1, p2 + length};
    }
}
