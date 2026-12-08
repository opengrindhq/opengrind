class LinkedStack {
public:
    void push(int val) {
        head = new ListNode(val, head);
        count++;
    }

    void pop() {
        if (head) {
            head = head->next;
            count--;
        }
    }

    int top() {
        return head ? head->val : -1;
    }

    int size() {
        return count;
    }

    bool isEmpty() {
        return head == nullptr;
    }

private:
    ListNode* head = nullptr;
    int count = 0;
};
