import React from 'react';
import Card from '../card/card.component';
import './card-list.styles.css';

// class CardList extends Component<any, any> {
//   render() {
//     const { monsters } = this.props;
//
//     return (
//       <div className="card-list">
//         {monsters.map((monster: any) => (
//           <Card monster={monster} key={monster.id} />
//         ))}
//       </div>
//     );
//   }
// }

const CardList = ({ monsters }: any) => (
  <div className="card-list">
    {monsters.map((monster: any) => (
      <Card monster={monster} key={monster.id} />
    ))}
  </div>
);

export default CardList;
