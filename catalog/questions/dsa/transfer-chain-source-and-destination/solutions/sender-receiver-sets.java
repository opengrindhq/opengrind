class Solution {
    public int[] transferChainEnds(int[][] transfers) {
        Set<Integer> senders = new HashSet<>();
        Set<Integer> receivers = new HashSet<>();
        for (int[] t : transfers) {
            senders.add(t[0]);
            receivers.add(t[1]);
        }
        int start = -1, end = -1;
        for (int s : senders)
            if (!receivers.contains(s)) start = s;
        for (int r : receivers)
            if (!senders.contains(r)) end = r;
        return new int[]{start, end};
    }
}
