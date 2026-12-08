class PeekingIterator {
public:
    PeekingIterator(Iterator iter) : it(iter) {
        has = it.hasNext();
        if (has) ahead = it.next();
    }

    int peek() {
        return ahead;
    }

    int next() {
        int value = ahead;
        has = it.hasNext();
        if (has) ahead = it.next();
        return value;
    }

    bool hasNext() {
        return has;
    }

private:
    Iterator it;
    bool has = false;
    int ahead = 0;
};
