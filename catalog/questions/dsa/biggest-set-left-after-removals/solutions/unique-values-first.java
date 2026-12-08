class Solution {
    public int largestSetSize(int[] first, int[] second) {
        int half = first.length / 2;
        Set<Integer> firstValues = new HashSet<>();
        for (int v : first) firstValues.add(v);
        Set<Integer> secondValues = new HashSet<>();
        for (int v : second) secondValues.add(v);
        int shared = 0;
        for (int v : firstValues) {
            if (secondValues.contains(v)) shared++;
        }
        int onlyFirst = Math.min(firstValues.size() - shared, half);
        int onlySecond = Math.min(secondValues.size() - shared, half);
        int spare = (half - onlyFirst) + (half - onlySecond);
        return onlyFirst + onlySecond + Math.min(shared, spare);
    }
}
