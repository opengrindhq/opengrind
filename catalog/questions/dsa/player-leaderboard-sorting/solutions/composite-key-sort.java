class Solution {
    public List<String> sortLeaderboard(String[] names, int[] scores) {
        Integer[] order = new Integer[names.length];
        for (int i = 0; i < order.length; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> scores[a] != scores[b] ? Integer.compare(scores[b], scores[a]) : names[a].compareTo(names[b]));
        List<String> out = new ArrayList<>();
        for (int i : order) out.add(names[i] + " " + scores[i]);
        return out;
    }
}
