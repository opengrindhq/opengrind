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
        int ownFirst = firstValues.size() - shared;
        int ownSecond = secondValues.size() - shared;
        // A value only one list has can be kept nowhere else, so these fill the places first.
        int keptFirst = Math.min(ownFirst, half);
        int keptSecond = Math.min(ownSecond, half);
        // A shared value can use a leftover place in either list.
        int spare = (half - keptFirst) + (half - keptSecond);
        int keptShared = Math.min(shared, spare);
        return keptFirst + keptSecond + keptShared;
    }
}
