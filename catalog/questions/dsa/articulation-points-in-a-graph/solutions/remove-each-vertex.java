import java.util.*;

class Solution {
    public int[] findArticulationPoints(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] edge : edges) {
            adj.get(edge[0]).add(edge[1]);
            adj.get(edge[1]).add(edge[0]);
        }
        int before = findPieces(n, adj, -1).size();
        List<Integer> result = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            List<List<Integer>> pieces = findPieces(n, adj, v);
            if (pieces.size() > before) result.add(v);
        }
        if (result.isEmpty()) return new int[] {-1};
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }

    private List<List<Integer>> findPieces(int n, List<List<Integer>> adj, int removed) {
        TreeSet<Integer> left = new TreeSet<>(); // vertices in no piece yet
        for (int v = 0; v < n; v++) left.add(v);
        left.remove(removed); // -1 removes nothing
        List<List<Integer>> found = new ArrayList<>();
        while (!left.isEmpty()) {
            List<Integer> piece = new ArrayList<>();
            piece.add(left.pollFirst());
            for (int i = 0; i < piece.size(); i++) { // piece grows as it is read
                int here = piece.get(i);
                for (int to : adj.get(here)) {
                    if (left.remove(to)) piece.add(to);
                }
            }
            found.add(piece);
        }
        return found;
    }
}
