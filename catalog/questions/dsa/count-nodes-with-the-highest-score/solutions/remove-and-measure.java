class Solution {
    public int countHighestScoreNodes(int[] parents) {
        int n = parents.length;
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) neighbours.add(new ArrayList<>());
        for (int i = 1; i < n; i++) {
            neighbours.get(i).add(parents[i]);
            neighbours.get(parents[i]).add(i);
        }
        long best = 0;
        int count = 0;
        for (int removed = 0; removed < n; removed++) {
            long score = 1;
            List<Integer> sizes = new ArrayList<>();
            // The piece each node is in: 0 until a walk reaches it, -1 for the removed node.
            int[] piece = new int[n];
            piece[removed] = -1;
            // Each neighbour of the removed node starts its own piece; the pieces never meet in a tree.
            for (int start : neighbours.get(removed)) {
                int number = sizes.size() + 1;
                List<Integer> group = new ArrayList<>();
                group.add(start);
                for (int k = 0; k < group.size(); k++) {
                    int x = group.get(k);
                    piece[x] = number;
                    for (int y : neighbours.get(x)) {
                        if (piece[y] == 0) group.add(y);
                    }
                }
                sizes.add(group.size());
                score *= group.size();
            }
            if (score > best) {
                best = score;
                count = 1;
            } else if (score == best) {
                count++;
            }
        }
        return count;
    }
}
