class Solution {
    public Node treeToDll(Node root) {
        Node head = null, prev = null, cur = root;
        while (cur != null) {
            if (cur.left == null) {
                Node nxt = cur.right;
                if (prev == null) head = cur;
                else { prev.right = cur; cur.left = prev; }
                prev = cur;
                cur = nxt;
            } else {
                Node pred = cur.left;
                while (pred.right != null && pred.right != cur) pred = pred.right;
                if (pred.right == null) {
                    pred.right = cur;
                    cur = cur.left;
                } else {
                    pred.right = null;
                    Node nxt = cur.right;
                    if (prev == null) head = cur;
                    else { prev.right = cur; cur.left = prev; }
                    prev = cur;
                    cur = nxt;
                }
            }
        }
        return head;
    }
}
