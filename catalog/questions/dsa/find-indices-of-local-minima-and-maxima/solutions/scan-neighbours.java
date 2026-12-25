class Solution {
    public List<List<Integer>> findExtrema(int[] arr) {
        int n = arr.length;
        List<Integer> minima = new ArrayList<>();
        List<Integer> maxima = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            boolean lower = true, higher = true;
            for (int j : new int[]{i - 1, i + 1}) {
                if (j < 0 || j >= n) continue;
                if (arr[i] >= arr[j]) lower = false;
                if (arr[i] <= arr[j]) higher = false;
            }
            if (lower) minima.add(i);
            if (higher) maxima.add(i);
        }
        if (minima.isEmpty()) minima.add(-1);
        if (maxima.isEmpty()) maxima.add(-1);
        return Arrays.asList(minima, maxima);
    }
}
