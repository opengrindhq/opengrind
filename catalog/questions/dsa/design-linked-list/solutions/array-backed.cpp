class MyLinkedList {
    vector<int> items;

public:
    MyLinkedList() {}

    int get(int index) {
        return 0 <= index && index < (int)items.size() ? items[index] : -1;
    }

    void addAtHead(int val) { items.insert(items.begin(), val); }

    void addAtTail(int val) { items.push_back(val); }

    void addAtIndex(int index, int val) {
        if (0 <= index && index <= (int)items.size()) items.insert(items.begin() + index, val);
    }

    void deleteAtIndex(int index) {
        if (0 <= index && index < (int)items.size()) items.erase(items.begin() + index);
    }
};
