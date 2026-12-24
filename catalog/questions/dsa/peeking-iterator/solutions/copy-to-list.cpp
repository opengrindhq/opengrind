class PeekingIterator {
public:
    // Drain the iterator into a list once, then walk the list with a position.
    PeekingIterator(Iterator iterator) {
        while (iterator.hasNext()) values.push_back(iterator.next());
    }

    int peek() {
        return values[pos];
    }

    int next() {
        int value = values[pos];
        pos += 1;
        return value;
    }

    bool hasNext() {
        return pos < values.size();
    }

private:
    vector<int> values;
    size_t pos = 0;
};
