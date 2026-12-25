class Solution {
public:
    int countTriplets(Node* head, int x) {
        Node* tail = head;
        while (tail->next) tail = tail->next;
        int count = 0;
        for (Node* first = head; first; first = first->next) {
            Node* left = first->next;
            Node* right = tail;
            while (left != right && right->next != left) {
                int fixed = first->val;
                int low = left->val;
                int high = right->val;
                long long total = (long long)fixed + low + high;
                if (total == x) {
                    count++;
                    left = left->next;
                    right = right->prev;
                } else if (total < x) {
                    left = left->next;
                } else {
                    right = right->prev;
                }
            }
        }
        return count;
    }
};
