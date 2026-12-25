class LinkedStack {
public:
    void push(int val) {
        ListNode* node = new ListNode(val, nullptr);
        if (head == nullptr) {
            head = node;
            return;
        }
        ListNode* last = head;
        while (last->next != nullptr) {
            last = last->next;
        }
        last->next = node;
    }

    void pop() {
        if (head == nullptr) {
            return;
        }
        if (head->next == nullptr) {
            head = nullptr;
            return;
        }
        ListNode* before = head;
        while (before->next->next != nullptr) {
            before = before->next;
        }
        before->next = nullptr;
    }

    int top() {
        if (head == nullptr) {
            return -1;
        }
        ListNode* last = head;
        while (last->next != nullptr) {
            last = last->next;
        }
        return last->val;
    }

    int size() {
        int count = 0;
        ListNode* node = head;
        while (node != nullptr) {
            count++;
            node = node->next;
        }
        return count;
    }

    bool isEmpty() {
        return head == nullptr;
    }

private:
    ListNode* head = nullptr;
};
