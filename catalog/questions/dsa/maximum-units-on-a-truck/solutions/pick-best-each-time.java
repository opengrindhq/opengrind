class Solution {
    public int maximumUnits(int[][] boxTypes, int truckSize) {
        List<Integer> unused = new ArrayList<>();
        for (int i = 0; i < boxTypes.length; i++) {
            unused.add(i);
        }
        int total = 0, loaded = 0;
        while (!unused.isEmpty() && loaded < truckSize) {
            int at = 0;
            for (int k = 1; k < unused.size(); k++) {
                if (boxTypes[unused.get(k)][1] > boxTypes[unused.get(at)][1]) {
                    at = k;
                }
            }
            int best = unused.remove(at);
            int count = boxTypes[best][0], units = boxTypes[best][1];
            int room = truckSize - loaded;
            int take = Math.min(count, room);
            int gain = take * units;
            total += gain;
            loaded += take;
        }
        return total;
    }
}
