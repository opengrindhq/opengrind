class Skiplist {
    struct Node {
        int val;
        Node* next;
        Node(int v, Node* n) : val(v), next(n) {}
    };

    Node* head;  // smaller than every value, so every walk starts from it

    // The last node whose value is below num.
    Node* lastBelow(int num) {
        Node* node = head;
        while (node->next && node->next->val < num) node = node->next;
        return node;
    }

public:
    Skiplist() : head(new Node(-1, nullptr)) {}

    bool search(int target) {
        Node* at = head;
        while (at->next && at->next->val < target) at = at->next;
        Node* found = at->next;  // the first value that is not below target
        return found && found->val == target;
    }

    void add(int num) {
        Node* before = lastBelow(num);
        before->next = new Node(num, before->next);
    }

    bool erase(int num) {
        Node* before = lastBelow(num);
        Node* target = before->next;
        if (!target || target->val != num) return false;
        before->next = target->next;
        delete target;
        return true;
    }
};
