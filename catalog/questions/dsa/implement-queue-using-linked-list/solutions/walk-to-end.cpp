using namespace std;

class MyQueue {
public:
    MyQueue() : head(nullptr) {}

    void push(int x) {
        QNode* node = new QNode(x);
        if (head == nullptr) {
            head = node;
            return;
        }
        QNode* last = head;
        while (last->next != nullptr) {
            last = last->next;
        }
        last->next = node;
    }

    int pop() {
        if (head == nullptr) return -1;
        QNode* node = head;
        head = node->next;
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
};
