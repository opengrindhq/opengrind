class Solution {
    public String crackSafe(int n, int k) {
        int nodes = 1;
        for (int i = 0; i < n - 1; i++) nodes *= k;
        int[] nextDigit = new int[nodes];
        int[] nodeStack = new int[nodes * k + 1];
        int[] digitStack = new int[nodes * k + 1];
        nodeStack[0] = 0;
        digitStack[0] = -1;
        int top = 1;
        StringBuilder out = new StringBuilder();
        while (top > 0) {
            int v = nodeStack[top - 1];
            if (nextDigit[v] < k) {
                int d = nextDigit[v]++;
                nodeStack[top] = (v * k + d) % nodes;
                digitStack[top] = d;
                top++;
            } else {
                top--;
                int d = digitStack[top];
                if (d >= 0) out.append((char) ('0' + d));
            }
        }
        out.reverse();
        StringBuilder res = new StringBuilder();
        for (int i = 0; i < n - 1; i++) res.append('0');
        return res.append(out).toString();
    }
}
