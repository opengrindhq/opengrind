class Solution {
    // Puts each remaining piece at position i of the order in turn, then orders the rest.
    private boolean orders(int[] arr, int[][] order, int i) {
        if (i == order.length) {
            List<Integer> joined = new ArrayList<>();
            for (int[] piece : order) {
                for (int v : piece) joined.add(v);
            }
            if (joined.size() != arr.length) return false;
            for (int at = 0; at < arr.length; at++) {
                if (joined.get(at) != arr[at]) return false;
            }
            return true;
        }
        for (int j = i; j < order.length; j++) {
            swap(order, i, j);
            if (orders(arr, order, i + 1)) return true;
            swap(order, i, j);
        }
        return false;
    }

    private void swap(int[][] order, int i, int j) {
        int[] piece = order[i];
        order[i] = order[j];
        order[j] = piece;
    }

    public boolean canFormArray(int[] arr, int[][] pieces) {
        return orders(arr, pieces.clone(), 0);
    }
}
