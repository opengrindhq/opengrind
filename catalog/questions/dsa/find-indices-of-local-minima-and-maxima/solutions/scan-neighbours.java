class Solution {
    public List<List<Integer>> findExtrema(int[] arr) {
        int n = arr.length;
        List<Integer> minima = new ArrayList<>();
        List<Integer> maxima = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            boolean lowerThanAll = true, higherThanAll = true;
            for (int j : new int[]{i - 1, i + 1}) {
                if (j < 0 || j >= n) continue;
                if (arr[i] >= arr[j]) lowerThanAll = false;
                if (arr[i] <= arr[j]) higherThanAll = false;
            }
            if (lowerThanAll) minima.add(i);
            if (higherThanAll) maxima.add(i);
        }
        if (minima.isEmpty()) minima.add(-1);
        if (maxima.isEmpty()) maxima.add(-1);
        return Arrays.asList(minima, maxima);
    }
}
