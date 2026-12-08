using namespace std;

class MyQueue {
public:
    MyQueue() : head(nullptr), tail(nullptr) {}

    void push(int x) {
        QNode* node = new QNode(x);
        if (tail == nullptr) {
            head = tail = node;
        } else {
            tail->next = node;
            tail = node;
        }
    }

    int pop() {
        if (head == nullptr) return -1;
        QNode* node = head;
        head = node->next;
        if (head == nullptr) tail = nullptr;
        int val = node->val;
        delete node;
        return val;
    }

private:
    struct QNode {
        int val;
        QNode* next;
        explicit QNode(int v) : val(v), next(nullptr) {}
    };
    QNode* head;
    QNode* tail;
};
