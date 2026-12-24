class MyLinkedList {
    struct Cell {
        int val;
        Cell* next;
        Cell(int v, Cell* n) : val(v), next(n) {}
    };
    Cell* head;  // placeholder in front of the first value
    int size;

public:
    MyLinkedList() : head(new Cell(0, nullptr)), size(0) {}

    int get(int index) {
        if (index < 0 || index >= size) return -1;
        Cell* node = head->next;
        for (int i = 0; i < index; i++) node = node->next;
        return node->val;
    }

    void addAtHead(int val) {
        head->next = new Cell(val, head->next);
        size++;
    }

    void addAtTail(int val) {
        Cell* prev = head;
        while (prev->next != nullptr) prev = prev->next;
        prev->next = new Cell(val, nullptr);
        size++;
    }

    void addAtIndex(int index, int val) {
        if (index > size) return;
        Cell* prev = head;
        for (int i = 0; i < index; i++) prev = prev->next;
        prev->next = new Cell(val, prev->next);
        size++;
    }

    void deleteAtIndex(int index) {
        if (index < 0 || index >= size) return;
        Cell* prev = head;
        for (int i = 0; i < index; i++) prev = prev->next;
        Cell* gone = prev->next;
        prev->next = gone->next;
        delete gone;
        size--;
    }
};
