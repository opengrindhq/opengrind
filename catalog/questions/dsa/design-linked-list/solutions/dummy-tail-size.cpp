class MyLinkedList {
    struct Cell {
        int val;
        Cell* next;
        Cell(int v, Cell* n) : val(v), next(n) {}
    };
    Cell* head;  // placeholder in front of the first value
    Cell* tail;
    int size;

public:
    MyLinkedList() : head(new Cell(0, nullptr)), tail(head), size(0) {}

    int get(int index) {
        if (index < 0 || index >= size) return -1;
        Cell* node = head->next;
        for (int i = 0; i < index; i++) node = node->next;
        return node->val;
    }

    void addAtHead(int val) { addAtIndex(0, val); }

    void addAtTail(int val) {
        Cell* node = new Cell(val, nullptr);
        tail->next = node;
        tail = node;
        size++;
    }

    void addAtIndex(int index, int val) {
        if (index > size) return;
        if (index == size) {
            addAtTail(val);
            return;
        }
        Cell* prev = head;
        for (int i = 0; i < index; i++) prev = prev->next;
        Cell* added = new Cell(val, prev->next);  // its own link first
        prev->next = added;
        size++;
    }

    void deleteAtIndex(int index) {
        if (index < 0 || index >= size) return;
        Cell* prev = head;
        for (int i = 0; i < index; i++) prev = prev->next;
        Cell* gone = prev->next;
        prev->next = gone->next;
        if (index == size - 1) tail = prev;
        delete gone;
        size--;
    }
};
