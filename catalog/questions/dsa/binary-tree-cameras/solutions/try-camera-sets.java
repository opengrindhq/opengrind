import java.util.ArrayList;
import java.util.List;

class Solution {
    private final List<TreeNode> nodes = new ArrayList<>();
    // For each node's place in nodes: the places from which a camera watches it.
    private final List<List<Integer>> around = new ArrayList<>();

    public int minCameraCover(TreeNode root) {
        nodes.clear();
        around.clear();
        gather(root, -1);
        int n = nodes.size();
        for (int k = 0; k <= n; k++) {
            // The places in nodes of the k cameras, in increasing order.
            int[] cameras = new int[k];
            for (int i = 0; i < k; i++) {
                cameras[i] = i;
            }
            do {
                boolean[] chosen = new boolean[n];
                for (int camera : cameras) {
                    chosen[camera] = true;
                }
                int bare = firstBare(chosen);
                if (bare == -1) {
                    return k;
                }
            } while (nextSet(cameras, n));
        }
        return n;
    }

    private void gather(TreeNode node, int parent) {
        if (node == null) {
            return;
        }
        int place = nodes.size();
        nodes.add(node);
        around.add(new ArrayList<>(List.of(place)));
        if (parent != -1) {
            around.get(place).add(parent);
            around.get(parent).add(place);
        }
        gather(node.left, place);
        gather(node.right, place);
    }

    // The first node that no camera watches, or -1.
    private int firstBare(boolean[] chosen) {
        for (int i = 0; i < chosen.length; i++) {
            boolean watched = false;
            for (int w : around.get(i)) {
                if (chosen[w]) {
                    watched = true;
                }
            }
            if (!watched) {
                return i;
            }
        }
        return -1;
    }

    // Moves on to the next set of the same size. False after the last one.
    private boolean nextSet(int[] cameras, int n) {
        int k = cameras.length;
        int i = k - 1;
        while (i >= 0 && cameras[i] == n - k + i) {
            i--;
        }
        if (i < 0) {
            return false;
        }
        cameras[i]++;
        for (int j = i + 1; j < k; j++) {
            cameras[j] = cameras[j - 1] + 1;
        }
        return true;
    }
}
