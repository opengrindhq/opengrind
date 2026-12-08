// The checks for request bodies, written by hand. A body is read in two passes:
//
// 1. read(): each field turns the JSON value into its type. Text may come as a number, a whole number as a string
//    of digits; a value that can't be read (an object for a number, letters for a quantity) makes the whole body
//    unreadable, a 400 "the request body is missing or is not valid JSON".
// 2. check(): each field's rules, in the form's order. The first that fails is the 400, naming the field and where
//    in it: `lines[0].quantity: must be greater than or equal to 1`.
//
// A field is `{read(value), check(value)}`; check() returns null or `{path, message}`, where `path` is the place
// inside the field (`''` for the field itself, `[0].quantity` inside a list).

/** The body has a value of the wrong type somewhere. */
class UnreadableBody extends Error {
  constructor() {
    super('unreadable body');
    this.name = 'UnreadableBody';
  }
}

const MESSAGES = Object.freeze({
  notNull: 'must not be null',
  notBlank: 'must not be blank',
  notEmpty: 'must not be empty',
  email: 'must be a well-formed email address',
});

const INT_MAX = 2 ** 31 - 1;
const EMAIL = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

function unreadable() {
  throw new UnreadableBody();
}

function problem(message, path = '') {
  return { path, message };
}

function isObject(value) {
  return value !== null && typeof value === 'object' && !Array.isArray(value);
}

/**
 * Text. `notBlank` refuses missing text and text that is only spaces; `max` (and `min`) bound its length;
 * `pattern` must match all of it, else `patternMessage`. The services trim it.
 */
function text({ notBlank = false, min = 0, max = null, pattern = null, patternMessage = null, email = false } = {}) {
  return {
    read(value) {
      if (value == null) return null;
      if (typeof value === 'string') return value;
      if (typeof value === 'number' || typeof value === 'boolean') return String(value);
      return unreadable();
    },
    check(value) {
      if (notBlank && (value == null || value.trim() === '')) return problem(MESSAGES.notBlank);
      if (value == null) return null;
      if (max !== null && (value.length < min || value.length > max)) {
        return problem(`size must be between ${min} and ${max}`);
      }
      if (email && value !== '' && !EMAIL.test(value)) return problem(MESSAGES.email);
      if (pattern !== null && !new RegExp(`^(?:${pattern.source})$`).test(value)) return problem(patternMessage);
      return null;
    },
  };
}

/**
 * A whole number: a JSON number (a fraction is cut to its whole part) or a string of digits. `id` allows any safe
 * integer; anything else must fit in 32 bits. `required` refuses a missing one.
 */
function wholeNumber({ required = false, min = null, max = null, id = false } = {}) {
  const limit = id ? Number.MAX_SAFE_INTEGER : INT_MAX;
  return {
    read(value) {
      if (value == null) return null;
      let number;
      if (typeof value === 'number') number = Math.trunc(value);
      else if (typeof value === 'string') {
        const trimmed = value.trim();
        if (trimmed === '') return null;
        if (!/^[+-]?\d+$/.test(trimmed)) return unreadable();
        number = Number(trimmed);
      } else return unreadable();
      if (!Number.isFinite(number) || number > limit || number < -limit - 1) return unreadable();
      return number;
    },
    check(value) {
      if (value == null) return required ? problem(MESSAGES.notNull) : null;
      if (min !== null && value < min) return problem(`must be greater than or equal to ${min}`);
      if (max !== null && value > max) return problem(`must be less than or equal to ${max}`);
      return null;
    },
  };
}

/** true or false (or the strings "true" and "false"). */
function yesNo({ required = false } = {}) {
  return {
    read(value) {
      if (value == null) return null;
      if (typeof value === 'boolean') return value;
      if (value === 'true' || value === 'false') return value === 'true';
      return unreadable();
    },
    check(value) {
      return value == null && required ? problem(MESSAGES.notNull) : null;
    },
  };
}

/** One of a fixed list of names, written exactly. */
function oneOf(names, { required = false } = {}) {
  return {
    read(value) {
      if (value == null || value === '') return null;
      if (typeof value === 'string' && names.includes(value)) return value;
      return unreadable();
    },
    check(value) {
      return value == null && required ? problem(MESSAGES.notNull) : null;
    },
  };
}

/** A JSON list of items, each read and checked by the form `item`. `notEmpty` refuses a missing or empty list. */
function list(item, { notEmpty = false, max = null } = {}) {
  return {
    read(value) {
      if (value == null) return null;
      if (!Array.isArray(value)) return unreadable();
      return value.map((entry) => {
        if (entry == null) return null;
        if (!isObject(entry)) return unreadable();
        return item.read(entry);
      });
    },
    check(value) {
      if (value == null || value.length === 0) return notEmpty ? problem(MESSAGES.notEmpty) : null;
      if (max !== null && value.length > max) return problem(`size must be between 0 and ${max}`);
      for (let i = 0; i < value.length; i += 1) {
        if (value[i] === null) return problem(MESSAGES.notNull, `[${i}]`);
        const inner = item.check(value[i]);
        if (inner) return problem(inner.message, `[${i}].${inner.path}`);
      }
      return null;
    },
  };
}

/** A JSON object read and checked by the form `inner`. */
function nested(inner, { required = false } = {}) {
  return {
    read(value) {
      if (value == null) return null;
      if (!isObject(value)) return unreadable();
      return inner.read(value);
    },
    check(value) {
      if (value == null) return required ? problem(MESSAGES.notNull) : null;
      const found = inner.check(value);
      return found && problem(found.message, `.${found.path}`);
    },
  };
}

/**
 * A form: named fields. read() reads each; check() returns the first failure as `{path, message}` with the path from
 * the field's name, or null. Fields the body has and the form doesn't are ignored.
 */
function form(fields) {
  return {
    read(data) {
      const values = {};
      for (const [name, field] of Object.entries(fields)) values[name] = field.read(data[name]);
      return values;
    },
    check(values) {
      for (const [name, field] of Object.entries(fields)) {
        const found = field.check(values[name]);
        if (found) return problem(found.message, `${name}${found.path}`);
      }
      return null;
    },
  };
}

module.exports = { UnreadableBody, MESSAGES, text, wholeNumber, yesNo, oneOf, list, nested, form };
